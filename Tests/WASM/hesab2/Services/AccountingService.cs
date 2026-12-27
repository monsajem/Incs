using System.Globalization;
using Hesab2.Models;
using Monsajem_Incs.Database.Base;

namespace Hesab2.Services;

public sealed class AccountingService
{
    private static readonly AccountDefinition[] Chart =
    {
        new() { Code = "1001", Name = "صندوق", Category = "دارایی جاری", NormalDebit = true },
        new() { Code = "1002", Name = "بانک", Category = "دارایی جاری", NormalDebit = true },
        new() { Code = "1101", Name = "حساب‌های دریافتنی", Category = "دارایی جاری", NormalDebit = true },
        new() { Code = "1201", Name = "موجودی کالا", Category = "دارایی جاری", NormalDebit = true },
        new() { Code = "2101", Name = "حساب‌های پرداختنی", Category = "بدهی جاری", NormalDebit = false },
        new() { Code = "3101", Name = "سرمایه", Category = "حقوق مالکانه", NormalDebit = false },
        new() { Code = "4101", Name = "فروش", Category = "درآمد", NormalDebit = false },
        new() { Code = "5101", Name = "بهای تمام‌شده کالای فروش‌رفته", Category = "هزینه", NormalDebit = true },
        new() { Code = "6101", Name = "هزینه‌های عمومی", Category = "هزینه", NormalDebit = true }
    };

    private readonly object _gate;
    private readonly AccountingStore _store;

    public AccountingService(AccountingStore store)
    {
        _store = store;
        _gate = store.SyncRoot;
    }

    private static T[] ReadAll<T, TKey>(Table<T, TKey> table)
        where TKey : IComparable<TKey>
        => table.Select(item => item.Value).ToArray();

    public IReadOnlyList<AccountDefinition> GetAccounts() => Chart.ToArray();

    public IReadOnlyList<Contact> GetContacts()
    {
        lock (_gate)
            return ReadAll(_store.Contacts)
                .Where(item => item.IsActive)
                .OrderBy(item => item.Name)
                .ToArray();
    }

    public IReadOnlyList<Product> GetProducts()
    {
        lock (_gate)
            return ReadAll(_store.Products)
                .Where(item => item.IsActive)
                .OrderBy(item => item.Name)
                .ToArray();
    }

    public IReadOnlyList<InvoiceSummary> GetInvoiceSummaries()
    {
        lock (_gate)
            return ReadAll(_store.Invoices)
                .OrderByDescending(item => item.Date)
                .ThenByDescending(item => item.Number)
                .Select(MakeInvoiceSummary)
                .ToArray();
    }

    public IReadOnlyList<InvoiceSummary> GetPendingInvoiceSummaries()
    {
        lock (_gate)
            return ReadAll(_store.Invoices)
                .Select(MakeInvoiceSummary)
                .Where(item => item.Remaining > 0)
                .OrderBy(item => item.Invoice.Date)
                .ToArray();
    }

    public IReadOnlyList<Payment> GetPayments()
    {
        lock (_gate)
            return ReadAll(_store.Payments)
                .OrderByDescending(item => item.Date)
                .ThenByDescending(item => item.Number)
                .ToArray();
    }

    public IReadOnlyList<JournalEntry> GetJournalEntries()
    {
        lock (_gate)
            return ReadAll(_store.JournalEntries)
                .OrderByDescending(item => item.Date)
                .ThenByDescending(item => item.Number)
                .ToArray();
    }

    public Contact SaveContact(Contact input)
    {
        lock (_gate)
        {
            if (string.IsNullOrWhiteSpace(input.Name) || string.IsNullOrWhiteSpace(input.Code))
                throw new InvalidOperationException("کد و نام طرف‌حساب الزامی است.");

            var id = string.IsNullOrWhiteSpace(input.Id)
                ? Guid.NewGuid().ToString("N")
                : input.Id;
            var code = input.Code.Trim();

            var duplicate = ReadAll(_store.Contacts).Any(item =>
                item.Id != id &&
                string.Equals(item.Code, code, StringComparison.OrdinalIgnoreCase));
            if (duplicate)
                throw new InvalidOperationException("این کد شخص قبلاً ثبت شده است.");

            var existing = _store.Contacts.GetItemOrDefaultItem(id);
            if (existing is null)
            {
                _store.Contacts.Insert(new Contact
                {
                    Id = id,
                    Code = code,
                    Name = input.Name.Trim(),
                    Kind = input.Kind,
                    Phone = input.Phone.Trim(),
                    Address = input.Address.Trim(),
                    Notes = input.Notes.Trim(),
                    IsActive = true
                });
            }
            else
            {
                _store.Contacts.Update(id, current =>
                {
                    current.Code = code;
                    current.Name = input.Name.Trim();
                    current.Kind = input.Kind;
                    current.Phone = input.Phone.Trim();
                    current.Address = input.Address.Trim();
                    current.Notes = input.Notes.Trim();
                    current.IsActive = true;
                });
            }

            _store.AddAudit("contact.saved", id, $"ذخیره طرف‌حساب: {input.Name.Trim()}");
            return _store.Contacts.GetItem(id).Value;
        }
    }

    public Product SaveProduct(Product input)
    {
        lock (_gate)
        {
            if (string.IsNullOrWhiteSpace(input.Name) || string.IsNullOrWhiteSpace(input.Code))
                throw new InvalidOperationException("کد و نام کالا الزامی است.");
            if (input.PurchasePrice < 0 || input.SalePrice < 0)
                throw new InvalidOperationException("قیمت نمی‌تواند منفی باشد.");

            var id = string.IsNullOrWhiteSpace(input.Id)
                ? Guid.NewGuid().ToString("N")
                : input.Id;
            var code = input.Code.Trim();
            var duplicate = ReadAll(_store.Products).Any(item =>
                item.Id != id &&
                string.Equals(item.Code, code, StringComparison.OrdinalIgnoreCase));
            if (duplicate)
                throw new InvalidOperationException("این کد کالا قبلاً ثبت شده است.");

            var existing = _store.Products.GetItemOrDefaultItem(id);
            if (existing is null)
            {
                _store.Products.Insert(new Product
                {
                    Id = id,
                    Code = code,
                    Name = input.Name.Trim(),
                    Unit = string.IsNullOrWhiteSpace(input.Unit) ? "عدد" : input.Unit.Trim(),
                    PurchasePrice = input.PurchasePrice,
                    SalePrice = input.SalePrice,
                    AverageCost = input.PurchasePrice,
                    IsActive = true
                });
            }
            else
            {
                // Update only master-data fields; stock and relation views are
                // owned by inventory/posting operations and must be preserved.
                _store.Products.Update(id, current =>
                {
                    current.Code = code;
                    current.Name = input.Name.Trim();
                    current.Unit = string.IsNullOrWhiteSpace(input.Unit) ? "عدد" : input.Unit.Trim();
                    current.PurchasePrice = input.PurchasePrice;
                    current.SalePrice = input.SalePrice;
                    current.IsActive = true;
                });
            }

            _store.AddAudit("product.saved", id, $"ذخیره کالا: {input.Name.Trim()}");
            return _store.Products.GetItem(id).Value;
        }
    }

    public Invoice CreateInvoice(
        InvoiceKind kind,
        string contactId,
        string date,
        string notes,
        IEnumerable<InvoiceLineInput> lineInputs)
    {
        lock (_gate)
        {
            ValidateDate(date);
            var contact = _store.Contacts.GetItemOrDefaultItem(contactId)?.Value
                ?? throw new InvalidOperationException("طرف‌حساب انتخاب‌شده معتبر نیست.");

            if (kind == InvoiceKind.Sales && contact.Kind == ContactKind.Supplier)
                throw new InvalidOperationException("برای فاکتور فروش باید مشتری انتخاب شود.");
            if (kind == InvoiceKind.Purchase && contact.Kind == ContactKind.Customer)
                throw new InvalidOperationException("برای فاکتور خرید باید تأمین‌کننده انتخاب شود.");

            var inputs = lineInputs?.ToArray() ?? Array.Empty<InvoiceLineInput>();
            if (inputs.Length == 0)
                throw new InvalidOperationException("حداقل یک ردیف کالا وارد کنید.");

            var stagedStock = new Dictionary<string, (decimal OnHand, decimal AverageCost)>();
            var products = new Dictionary<string, Product>();
            var preparedLines = new List<(InvoiceLine Line, string ProductId)>();
            decimal subtotal = 0;
            decimal totalDiscount = 0;
            decimal costOfSales = 0;

            foreach (var input in inputs)
            {
                if (string.IsNullOrWhiteSpace(input.ProductId) ||
                    input.Quantity <= 0 || input.UnitPrice < 0 || input.Discount < 0)
                    throw new InvalidOperationException("کالا و تعداد معتبر لازم است؛ مبلغ‌ها نیز نباید منفی باشند.");

                if (!products.TryGetValue(input.ProductId, out var product))
                {
                    product = _store.Products.GetItemOrDefaultItem(input.ProductId)?.Value
                        ?? throw new InvalidOperationException("یکی از کالاهای فاکتور معتبر نیست.");
                    if (!product.IsActive)
                        throw new InvalidOperationException("یکی از کالاهای فاکتور غیرفعال است.");
                    products.Add(product.Id, product);
                }

                var gross = input.Quantity * input.UnitPrice;
                if (input.Discount > gross)
                    throw new InvalidOperationException("تخفیف ردیف نمی‌تواند از مبلغ ردیف بیشتر باشد.");

                var lineTotal = gross - input.Discount;
                var current = stagedStock.TryGetValue(product.Id, out var staged)
                    ? staged
                    : (OnHand: product.StockOnHand, AverageCost: product.AverageCost);

                decimal costUnitPrice;
                decimal newOnHand;
                decimal newAverageCost;

                if (kind == InvoiceKind.Sales)
                {
                    if (current.OnHand < input.Quantity)
                        throw new InvalidOperationException($"موجودی کالای «{product.Name}» کافی نیست.");

                    costUnitPrice = current.AverageCost;
                    newOnHand = current.OnHand - input.Quantity;
                    newAverageCost = current.AverageCost;
                    costOfSales += input.Quantity * costUnitPrice;
                }
                else
                {
                    costUnitPrice = lineTotal / input.Quantity;
                    newOnHand = current.OnHand + input.Quantity;
                    newAverageCost = newOnHand == 0
                        ? costUnitPrice
                        : ((current.OnHand * current.AverageCost) + lineTotal) / newOnHand;
                }

                stagedStock[product.Id] = (newOnHand, newAverageCost);
                preparedLines.Add((new InvoiceLine
                {
                    Id = Guid.NewGuid().ToString("N"),
                    Quantity = input.Quantity,
                    UnitPrice = input.UnitPrice,
                    Discount = input.Discount,
                    CostUnitPrice = costUnitPrice,
                    Total = lineTotal
                }, product.Id));

                subtotal += gross;
                totalDiscount += input.Discount;
            }

            var total = subtotal - totalDiscount;
            if (total <= 0)
                throw new InvalidOperationException("مبلغ نهایی فاکتور باید بیشتر از صفر باشد.");

            var prefix = kind == InvoiceKind.Sales ? "ف" : "خ";
            var sequence = ReadAll(_store.Invoices).Count(item => item.Kind == kind) + 1;
            var invoice = new Invoice
            {
                Id = Guid.NewGuid().ToString("N"),
                Number = $"{prefix}-{sequence:D6}",
                Kind = kind,
                Date = date,
                Notes = notes?.Trim() ?? "",
                Subtotal = subtotal,
                Discount = totalDiscount,
                Total = total
            };

            // Insert the parent first, then let the joined PartOfTable
            // relations maintain both sides of each relationship.
            _store.Invoices.Insert(invoice);
            _store.Contacts.Update(contact.Id, current => current.Invoices.Accept(invoice.Id));

            foreach (var prepared in preparedLines)
            {
                _store.InvoiceLines.Insert(prepared.Line);
                _store.Invoices.Update(invoice.Id,
                    current => current.Lines.Accept(prepared.Line.Id));
                _store.Products.Update(prepared.ProductId,
                    current => current.InvoiceLines.Accept(prepared.Line.Id));
            }

            foreach (var staged in stagedStock)
            {
                _store.Products.Update(staged.Key, current =>
                {
                    current.StockOnHand = staged.Value.OnHand;
                    current.AverageCost = staged.Value.AverageCost;
                });
            }

            var journalLines = new List<JournalLineInput>();
            if (kind == InvoiceKind.Sales)
            {
                journalLines.Add(MakeLine("1101", contact.Id, total, 0, "بابت فاکتور فروش"));
                journalLines.Add(MakeLine("4101", "", 0, total, "درآمد فروش"));
                if (costOfSales > 0)
                {
                    journalLines.Add(MakeLine("5101", "", costOfSales, 0, "بهای تمام‌شده"));
                    journalLines.Add(MakeLine("1201", "", 0, costOfSales, "خروج کالا از انبار"));
                }
            }
            else
            {
                journalLines.Add(MakeLine("1201", "", total, 0, "ورود کالا به انبار"));
                journalLines.Add(MakeLine("2101", contact.Id, 0, total, "بابت فاکتور خرید"));
            }

            var journal = CreateJournal(
                date,
                $"ثبت فاکتور {invoice.Number} - {contact.Name}",
                kind == InvoiceKind.Sales ? "فاکتور فروش" : "فاکتور خرید",
                journalLines,
                invoiceId: invoice.Id);

            _store.AddAudit("invoice.posted", invoice.Id,
                $"ثبت فاکتور {invoice.Number} برای {contact.Name} به مبلغ {total:N0}");

            return _store.Invoices.GetItem(invoice.Id).Value;
        }
    }

    public Payment RegisterPayment(
        string invoiceId,
        string date,
        decimal amount,
        PaymentMethod method,
        string reference)
    {
        lock (_gate)
        {
            ValidateDate(date);
            if (amount <= 0)
                throw new InvalidOperationException("مبلغ دریافت یا پرداخت باید بیشتر از صفر باشد.");

            var invoice = _store.Invoices.GetItemOrDefaultItem(invoiceId)?.Value
                ?? throw new InvalidOperationException("فاکتور پیدا نشد.");
            var summary = MakeInvoiceSummary(invoice);
            if (amount > summary.Remaining)
                throw new InvalidOperationException("مبلغ تسویه نمی‌تواند از مانده فاکتور بیشتر باشد.");

            var contact = invoice.Contact.Value;
            var sequence = ReadAll(_store.Payments).Length + 1;
            var payment = new Payment
            {
                Id = Guid.NewGuid().ToString("N"),
                Number = $"د-{sequence:D6}",
                Date = date,
                Method = method,
                Amount = amount,
                Reference = reference?.Trim() ?? ""
            };

            _store.Payments.Insert(payment);
            _store.Invoices.Update(invoice.Id,
                current => current.Payments.Accept(payment.Id));

            var cashAccount = method == PaymentMethod.Cash ? "1001" : "1002";
            var lines = invoice.Kind == InvoiceKind.Sales
                ? new List<JournalLineInput>
                {
                    MakeLine(cashAccount, "", amount, 0, "دریافت از مشتری"),
                    MakeLine("1101", contact.Id, 0, amount, "کاهش مطالبات مشتری")
                }
                : new List<JournalLineInput>
                {
                    MakeLine("2101", contact.Id, amount, 0, "کاهش بدهی تأمین‌کننده"),
                    MakeLine(cashAccount, "", 0, amount, "پرداخت به تأمین‌کننده")
                };

            _ = CreateJournal(
                date,
                $"تسویه فاکتور {invoice.Number}",
                invoice.Kind == InvoiceKind.Sales ? "دریافت از مشتری" : "پرداخت به تأمین‌کننده",
                lines,
                paymentId: payment.Id);

            _store.AddAudit("payment.posted", payment.Id,
                $"ثبت تسویه {payment.Number} برای فاکتور {invoice.Number} به مبلغ {amount:N0}");

            return _store.Payments.GetItem(payment.Id).Value;
        }
    }

    public JournalEntry CreateManualJournal(
        string date,
        string description,
        IEnumerable<JournalLineInput> lineInputs)
    {
        lock (_gate)
        {
            ValidateDate(date);
            if (string.IsNullOrWhiteSpace(description))
                throw new InvalidOperationException("شرح سند را وارد کنید.");

            var inputs = lineInputs?.ToArray() ?? Array.Empty<JournalLineInput>();
            if (inputs.Length < 2)
                throw new InvalidOperationException("سند باید حداقل دو ردیف داشته باشد.");

            var lines = new List<JournalLineInput>(inputs.Length);
            foreach (var line in inputs)
            {
                if (line.Debit < 0 || line.Credit < 0 ||
                    (line.Debit == 0 && line.Credit == 0) ||
                    (line.Debit > 0 && line.Credit > 0))
                    throw new InvalidOperationException("هر ردیف باید فقط یک مبلغ مثبت در ستون بدهکار یا بستانکار داشته باشد.");

                lines.Add(MakeLine(
                    line.AccountCode,
                    line.ContactId,
                    line.Debit,
                    line.Credit,
                    line.Description));
            }

            var journal = CreateJournal(date, description.Trim(), "سند دستی", lines);
            _store.AddAudit("journal.posted", journal.Id,
                $"ثبت سند دستی {journal.Number} به مبلغ {journal.TotalDebit:N0}");
            return journal;
        }
    }

    public void AdjustStock(
        string productId,
        string date,
        decimal quantityChange,
        decimal unitCost,
        string reason)
    {
        lock (_gate)
        {
            ValidateDate(date);
            if (quantityChange == 0)
                throw new InvalidOperationException("مقدار تعدیل نمی‌تواند صفر باشد.");
            if (string.IsNullOrWhiteSpace(reason))
                throw new InvalidOperationException("علت تعدیل موجودی را وارد کنید.");

            var product = _store.Products.GetItemOrDefaultItem(productId)?.Value
                ?? throw new InvalidOperationException("کالا پیدا نشد.");
            var newOnHand = product.StockOnHand + quantityChange;
            if (newOnHand < 0)
                throw new InvalidOperationException("موجودی کالا نمی‌تواند منفی شود.");

            decimal amount;
            var newAverageCost = product.AverageCost;
            List<JournalLineInput> lines;

            if (quantityChange > 0)
            {
                if (unitCost <= 0)
                    throw new InvalidOperationException("برای افزایش موجودی، بهای واحد باید بیشتر از صفر باشد.");

                amount = quantityChange * unitCost;
                newAverageCost = ((product.StockOnHand * product.AverageCost) + amount) / newOnHand;
                lines = new List<JournalLineInput>
                {
                    MakeLine("1201", "", amount, 0, "افزایش موجودی کالا"),
                    MakeLine("3101", "", 0, amount, "ثبت موجودی افتتاحیه/تعدیل")
                };
            }
            else
            {
                amount = Math.Abs(quantityChange) * product.AverageCost;
                if (amount <= 0)
                    throw new InvalidOperationException("برای کاهش موجودی، بهای میانگین کالا باید بیشتر از صفر باشد.");

                lines = new List<JournalLineInput>
                {
                    MakeLine("6101", "", amount, 0, "کسری یا ضایعات کالا"),
                    MakeLine("1201", "", 0, amount, "کاهش موجودی کالا")
                };
            }

            _ = CreateJournal(date, reason.Trim(), "تعدیل موجودی", lines);
            _store.Products.Update(product.Id, current =>
            {
                current.StockOnHand = newOnHand;
                current.AverageCost = newAverageCost;
            });

            _store.AddAudit("stock.adjusted", product.Id,
                $"تعدیل موجودی {product.Name}: تغییر {quantityChange:N2}");
        }
    }

    public IReadOnlyList<ContactBalance> GetContactBalances()
    {
        lock (_gate)
            return GetContactBalancesUnsafe();
    }

    private IReadOnlyList<ContactBalance> GetContactBalancesUnsafe()
    {
        var lines = ReadAll(_store.JournalLines);
        return ReadAll(_store.Contacts)
            .Where(contact => contact.IsActive)
            .OrderBy(contact => contact.Name)
            .Select(contact =>
            {
                var matching = lines.Where(line =>
                    line.Contact.Key is string id && id == contact.Id);
                return new ContactBalance
                {
                    Contact = contact,
                    Receivable = matching.Where(line => line.AccountCode == "1101")
                        .Sum(line => line.Debit - line.Credit),
                    Payable = matching.Where(line => line.AccountCode == "2101")
                        .Sum(line => line.Credit - line.Debit)
                };
            })
            .ToArray();
    }

    public IReadOnlyList<TrialBalanceRow> GetTrialBalance()
    {
        lock (_gate)
        {
            var lines = ReadAll(_store.JournalLines);
            return Chart.Select(account =>
            {
                var accountLines = lines.Where(line => line.AccountCode == account.Code);
                var debit = accountLines.Sum(line => line.Debit);
                var credit = accountLines.Sum(line => line.Credit);
                var netDebit = debit - credit;
                return new TrialBalanceRow
                {
                    Account = account,
                    TotalDebit = debit,
                    TotalCredit = credit,
                    BalanceDebit = Math.Max(0, netDebit),
                    BalanceCredit = Math.Max(0, -netDebit)
                };
            }).ToArray();
        }
    }

    public DashboardSummary GetDashboardSummary()
    {
        lock (_gate)
        {
            var contacts = ReadAll(_store.Contacts);
            var products = ReadAll(_store.Products);
            var invoices = ReadAll(_store.Invoices);
            var balances = GetContactBalancesUnsafe();
            var month = DateTime.Today.ToString("yyyy-MM", CultureInfo.InvariantCulture);
            var revenue = GetAccountBalanceUnsafe("4101");
            var cost = GetAccountBalanceUnsafe("5101");
            var expenses = GetAccountBalanceUnsafe("6101");
            var invoiceSummaries = invoices.Select(MakeInvoiceSummary).ToArray();

            return new DashboardSummary
            {
                CashAndBank = GetAccountBalanceUnsafe("1001") + GetAccountBalanceUnsafe("1002"),
                Receivables = balances.Sum(item => item.Receivable),
                Payables = balances.Sum(item => item.Payable),
                InventoryValue = GetAccountBalanceUnsafe("1201"),
                SalesThisMonth = invoices.Where(item => item.Kind == InvoiceKind.Sales &&
                    item.Date.StartsWith(month, StringComparison.Ordinal)).Sum(item => item.Total),
                PurchasesThisMonth = invoices.Where(item => item.Kind == InvoiceKind.Purchase &&
                    item.Date.StartsWith(month, StringComparison.Ordinal)).Sum(item => item.Total),
                Revenue = revenue,
                CostOfSales = cost,
                GeneralExpenses = expenses,
                NetProfit = revenue - cost - expenses,
                ContactCount = contacts.Count(item => item.IsActive),
                ProductCount = products.Count(item => item.IsActive),
                UnpaidInvoiceCount = invoiceSummaries.Count(item => item.Remaining > 0)
            };
        }
    }

    private InvoiceSummary MakeInvoiceSummary(Invoice invoice)
    {
        var payments = invoice.Payments is null
            ? Array.Empty<Payment>()
            : ReadAll(invoice.Payments);
        var paid = payments.Sum(item => item.Amount);
        return new InvoiceSummary
        {
            Invoice = invoice,
            Paid = paid,
            Remaining = Math.Max(0, invoice.Total - paid)
        };
    }

    private decimal GetAccountBalanceUnsafe(string accountCode)
    {
        var account = Chart.First(item => item.Code == accountCode);
        var lines = ReadAll(_store.JournalLines).Where(line => line.AccountCode == accountCode);
        var debit = lines.Sum(line => line.Debit);
        var credit = lines.Sum(line => line.Credit);
        return account.NormalDebit ? debit - credit : credit - debit;
    }

    private JournalLineInput MakeLine(
        string accountCode,
        string contactId,
        decimal debit,
        decimal credit,
        string description)
    {
        if (Chart.All(item => item.Code != accountCode))
            throw new InvalidOperationException("کد حساب در سرفصل‌های پایه وجود ندارد.");

        if (accountCode is "1101" or "2101")
        {
            if (string.IsNullOrWhiteSpace(contactId) ||
                _store.Contacts.GetItemOrDefaultItem(contactId) is null)
                throw new InvalidOperationException("برای حساب دریافتنی/پرداختنی باید طرف‌حساب معتبر انتخاب شود.");
        }
        else if (!string.IsNullOrWhiteSpace(contactId) &&
                 _store.Contacts.GetItemOrDefaultItem(contactId) is null)
        {
            throw new InvalidOperationException("طرف‌حساب انتخاب‌شده در ردیف سند معتبر نیست.");
        }

        return new JournalLineInput
        {
            AccountCode = accountCode,
            ContactId = contactId ?? "",
            Debit = debit,
            Credit = credit,
            Description = description
        };
    }

    private JournalEntry CreateJournal(
        string date,
        string description,
        string source,
        IEnumerable<JournalLineInput> lineInputs,
        string? invoiceId = null,
        string? paymentId = null)
    {
        var lines = lineInputs?.ToArray() ?? Array.Empty<JournalLineInput>();
        var debit = lines.Sum(item => item.Debit);
        var credit = lines.Sum(item => item.Credit);
        if (lines.Length < 2 || debit <= 0 || debit != credit)
            throw new InvalidOperationException("سند باید حداقل دو ردیف داشته و جمع بدهکار و بستانکار آن برابر و مثبت باشد.");

        foreach (var line in lines)
        {
            if (line.Debit < 0 || line.Credit < 0 ||
                (line.Debit == 0 && line.Credit == 0) ||
                (line.Debit > 0 && line.Credit > 0))
                throw new InvalidOperationException("مقادیر ردیف سند معتبر نیستند.");

            if (Chart.All(item => item.Code != line.AccountCode))
                throw new InvalidOperationException("کد حساب در سرفصل‌های پایه وجود ندارد.");

            if (!string.IsNullOrWhiteSpace(line.ContactId) &&
                _store.Contacts.GetItemOrDefaultItem(line.ContactId) is null)
                throw new InvalidOperationException("طرف‌حساب ردیف سند پیدا نشد.");
        }

        var sequence = ReadAll(_store.JournalEntries).Length + 1;
        var journal = new JournalEntry
        {
            Id = Guid.NewGuid().ToString("N"),
            Number = $"س-{sequence:D6}",
            Date = date,
            Description = description,
            Source = source,
            TotalDebit = debit,
            TotalCredit = credit
        };

        _store.JournalEntries.Insert(journal);
        foreach (var draft in lines)
        {
            var line = new JournalLine
            {
                Id = Guid.NewGuid().ToString("N"),
                AccountCode = draft.AccountCode,
                Debit = draft.Debit,
                Credit = draft.Credit,
                Description = draft.Description?.Trim() ?? ""
            };

            _store.JournalLines.Insert(line);
            _store.JournalEntries.Update(journal.Id,
                current => current.Lines.Accept(line.Id));

            if (!string.IsNullOrWhiteSpace(draft.ContactId))
            {
                _store.Contacts.Update(draft.ContactId,
                    current => current.JournalLines.Accept(line.Id));
            }
        }

        if (!string.IsNullOrWhiteSpace(invoiceId))
        {
            _store.Invoices.Update(invoiceId,
                current => current.JournalEntries.Accept(journal.Id));
        }

        if (!string.IsNullOrWhiteSpace(paymentId))
        {
            _store.Payments.Update(paymentId,
                current => current.JournalEntries.Accept(journal.Id));
        }

        return _store.JournalEntries.GetItem(journal.Id).Value;
    }

    private static void ValidateDate(string date)
    {
        if (!DateTime.TryParseExact(date, "yyyy-MM-dd",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            throw new InvalidOperationException("تاریخ باید معتبر باشد.");
    }
}
