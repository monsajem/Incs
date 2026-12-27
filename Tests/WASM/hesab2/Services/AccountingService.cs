using System.Globalization;
using System.Text.Json;
using Hesab2.Models;

namespace Hesab2.Services;

public sealed class AccountingService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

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

    private readonly object _gate = new();
    private readonly AccountingStore _store;
    private readonly List<Contact> _contacts = new();
    private readonly List<Product> _products = new();
    private readonly List<Invoice> _invoices = new();
    private readonly List<Payment> _payments = new();
    private readonly List<JournalEntry> _journalEntries = new();

    public AccountingService(AccountingStore store)
    {
        _store = store;
        foreach (var item in _store.ReadAll())
            Apply(item);
    }

    public IReadOnlyList<AccountDefinition> GetAccounts() => Chart.ToArray();

    public IReadOnlyList<Contact> GetContacts()
    {
        lock (_gate)
            return _contacts.Where(item => item.IsActive).OrderBy(item => item.Name).ToArray();
    }

    public IReadOnlyList<Product> GetProducts()
    {
        lock (_gate)
            return _products.Where(item => item.IsActive).OrderBy(item => item.Name).ToArray();
    }

    public IReadOnlyList<InvoiceSummary> GetInvoiceSummaries()
    {
        lock (_gate)
            return _invoices.OrderByDescending(item => item.Date)
                .ThenByDescending(item => item.Number)
                .Select(MakeInvoiceSummary).ToArray();
    }

    public IReadOnlyList<InvoiceSummary> GetPendingInvoiceSummaries()
    {
        lock (_gate)
            return _invoices.Select(MakeInvoiceSummary).Where(item => item.Remaining > 0)
                .OrderBy(item => item.Invoice.Date).ToArray();
    }

    public IReadOnlyList<Payment> GetPayments()
    {
        lock (_gate)
            return _payments.OrderByDescending(item => item.Date).ToArray();
    }

    public IReadOnlyList<JournalEntry> GetJournalEntries()
    {
        lock (_gate)
            return _journalEntries.OrderByDescending(item => item.Date)
                .ThenByDescending(item => item.Number).ToArray();
    }

    public Contact SaveContact(Contact input)
    {
        lock (_gate)
        {
            if (string.IsNullOrWhiteSpace(input.Name) || string.IsNullOrWhiteSpace(input.Code))
                throw new InvalidOperationException("کد و نام طرف‌حساب الزامی است.");

            var code = input.Code.Trim();
            if (_contacts.Any(item => item.Id != input.Id &&
                string.Equals(item.Code, code, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("این کد شخص قبلاً ثبت شده است.");

            var contact = new Contact
            {
                Id = string.IsNullOrWhiteSpace(input.Id) ? Guid.NewGuid().ToString("N") : input.Id,
                Code = code,
                Name = input.Name.Trim(),
                Kind = input.Kind,
                Phone = input.Phone.Trim(),
                Address = input.Address.Trim(),
                Notes = input.Notes.Trim(),
                IsActive = true
            };

            Commit("contact.saved", contact);
            return contact;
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

            var code = input.Code.Trim();
            if (_products.Any(item => item.Id != input.Id &&
                string.Equals(item.Code, code, StringComparison.OrdinalIgnoreCase)))
                throw new InvalidOperationException("این کد کالا قبلاً ثبت شده است.");

            var old = _products.FirstOrDefault(item => item.Id == input.Id);
            var product = new Product
            {
                Id = old?.Id ?? Guid.NewGuid().ToString("N"),
                Code = code,
                Name = input.Name.Trim(),
                Unit = string.IsNullOrWhiteSpace(input.Unit) ? "عدد" : input.Unit.Trim(),
                PurchasePrice = input.PurchasePrice,
                SalePrice = input.SalePrice,
                StockOnHand = old?.StockOnHand ?? 0,
                AverageCost = old?.AverageCost ?? input.PurchasePrice,
                IsActive = true
            };

            Commit("product.saved", product);
            return product;
        }
    }

    public Invoice CreateInvoice(
        InvoiceKind kind, string contactId, string date, string notes,
        IEnumerable<InvoiceLineInput> lineInputs)
    {
        lock (_gate)
        {
            ValidateDate(date);
            var contact = _contacts.FirstOrDefault(item => item.Id == contactId && item.IsActive)
                ?? throw new InvalidOperationException("طرف‌حساب انتخاب‌شده معتبر نیست.");

            if (kind == InvoiceKind.Sales && contact.Kind == ContactKind.Supplier)
                throw new InvalidOperationException("برای فاکتور فروش باید مشتری انتخاب شود.");
            if (kind == InvoiceKind.Purchase && contact.Kind == ContactKind.Customer)
                throw new InvalidOperationException("برای فاکتور خرید باید تأمین‌کننده انتخاب شود.");

            var inputs = lineInputs?.ToArray() ?? Array.Empty<InvoiceLineInput>();
            if (inputs.Length == 0)
                throw new InvalidOperationException("حداقل یک ردیف کالا وارد کنید.");

            var stagedStock = new Dictionary<string, (decimal OnHand, decimal AverageCost)>();
            var stockDeltas = new List<StockDelta>();
            var invoiceLines = new List<InvoiceLine>();
            decimal subtotal = 0;
            decimal totalDiscount = 0;
            decimal costOfSales = 0;

            foreach (var input in inputs)
            {
                if (input.Quantity <= 0 || input.UnitPrice < 0 || input.Discount < 0)
                    throw new InvalidOperationException("تعداد باید مثبت و مبلغ‌ها نباید منفی باشند.");

                var product = _products.FirstOrDefault(item => item.Id == input.ProductId && item.IsActive)
                    ?? throw new InvalidOperationException("یکی از کالاهای فاکتور معتبر نیست.");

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
                    newAverageCost = newOnHand == 0 ? costUnitPrice :
                        ((current.OnHand * current.AverageCost) + lineTotal) / newOnHand;
                }

                stagedStock[product.Id] = (newOnHand, newAverageCost);
                stockDeltas.Add(new StockDelta
                {
                    ProductId = product.Id,
                    NewOnHand = newOnHand,
                    NewAverageCost = newAverageCost
                });

                invoiceLines.Add(new InvoiceLine
                {
                    ProductId = product.Id,
                    ProductCode = product.Code,
                    ProductName = product.Name,
                    Unit = product.Unit,
                    Quantity = input.Quantity,
                    UnitPrice = input.UnitPrice,
                    Discount = input.Discount,
                    CostUnitPrice = costUnitPrice,
                    Total = lineTotal
                });

                subtotal += gross;
                totalDiscount += input.Discount;
            }

            var total = subtotal - totalDiscount;
            if (total <= 0)
                throw new InvalidOperationException("مبلغ نهایی فاکتور باید بیشتر از صفر باشد.");

            var prefix = kind == InvoiceKind.Sales ? "ف" : "خ";
            var sequence = _invoices.Count(item => item.Kind == kind) + 1;
            var invoice = new Invoice
            {
                Id = Guid.NewGuid().ToString("N"),
                Number = $"{prefix}-{sequence:D6}",
                Kind = kind,
                ContactId = contact.Id,
                ContactName = contact.Name,
                Date = date,
                Notes = notes?.Trim() ?? "",
                Lines = invoiceLines,
                Subtotal = subtotal,
                Discount = totalDiscount,
                Total = total
            };

            var journalLines = new List<JournalLine>();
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

            var journal = NewJournal(date, $"ثبت فاکتور {invoice.Number} - {contact.Name}",
                kind == InvoiceKind.Sales ? "فاکتور فروش" : "فاکتور خرید", journalLines);

            Commit("invoice.posted", new PostedInvoice
            {
                Invoice = invoice,
                Journal = journal,
                StockDeltas = stockDeltas
            });

            return invoice;
        }
    }

    public Payment RegisterPayment(
        string invoiceId, string date, decimal amount, PaymentMethod method, string reference)
    {
        lock (_gate)
        {
            ValidateDate(date);
            if (amount <= 0)
                throw new InvalidOperationException("مبلغ دریافت یا پرداخت باید بیشتر از صفر باشد.");

            var invoice = _invoices.FirstOrDefault(item => item.Id == invoiceId)
                ?? throw new InvalidOperationException("فاکتور انتخاب‌شده پیدا نشد.");
            var summary = MakeInvoiceSummary(invoice);
            if (amount > summary.Remaining)
                throw new InvalidOperationException("مبلغ واردشده از مانده فاکتور بیشتر است.");

            var payment = new Payment
            {
                Id = Guid.NewGuid().ToString("N"),
                Number = $"د-{_payments.Count + 1:D6}",
                InvoiceId = invoice.Id,
                InvoiceNumber = invoice.Number,
                ContactId = invoice.ContactId,
                ContactName = invoice.ContactName,
                Date = date,
                Method = method,
                Amount = amount,
                Reference = reference?.Trim() ?? ""
            };

            var cashAccount = method == PaymentMethod.Cash ? "1001" : "1002";
            var lines = invoice.Kind == InvoiceKind.Sales
                ? new List<JournalLine>
                {
                    MakeLine(cashAccount, "", amount, 0, "دریافت از مشتری"),
                    MakeLine("1101", invoice.ContactId, 0, amount, "کاهش مطالبات مشتری")
                }
                : new List<JournalLine>
                {
                    MakeLine("2101", invoice.ContactId, amount, 0, "کاهش بدهی به تأمین‌کننده"),
                    MakeLine(cashAccount, "", 0, amount, "پرداخت به تأمین‌کننده")
                };

            var journal = NewJournal(date,
                $"{(invoice.Kind == InvoiceKind.Sales ? "دریافت" : "پرداخت")} بابت فاکتور {invoice.Number}",
                "دریافت/پرداخت", lines);

            Commit("payment.posted", new PostedPayment { Payment = payment, Journal = journal });
            return payment;
        }
    }

    public JournalEntry CreateManualJournal(
        string date, string description, IEnumerable<JournalLineInput> inputLines)
    {
        lock (_gate)
        {
            ValidateDate(date);
            if (string.IsNullOrWhiteSpace(description))
                throw new InvalidOperationException("شرح سند را وارد کنید.");

            var lines = new List<JournalLine>();
            foreach (var input in inputLines ?? Array.Empty<JournalLineInput>())
            {
                if (input.Debit < 0 || input.Credit < 0 ||
                    (input.Debit > 0 && input.Credit > 0) ||
                    (input.Debit == 0 && input.Credit == 0))
                    throw new InvalidOperationException("هر ردیف باید فقط یک مبلغ بدهکار یا بستانکار مثبت داشته باشد.");

                lines.Add(MakeLine(input.AccountCode, input.ContactId,
                    input.Debit, input.Credit, input.Description));
            }

            if (lines.Count < 2)
                throw new InvalidOperationException("سند دستی حداقل به دو ردیف نیاز دارد.");

            var debit = lines.Sum(item => item.Debit);
            var credit = lines.Sum(item => item.Credit);
            if (debit <= 0 || debit != credit)
                throw new InvalidOperationException("جمع بدهکار و بستانکار باید برابر و بیشتر از صفر باشد.");

            var journal = NewJournal(date, description.Trim(), "سند دستی", lines);
            Commit("journal.posted", journal);
            return journal;
        }
    }

    public void AdjustStock(
        string productId, string date, decimal quantityChange, decimal unitCost, string reason)
    {
        lock (_gate)
        {
            ValidateDate(date);
            if (quantityChange == 0)
                throw new InvalidOperationException("مقدار تعدیل موجودی نمی‌تواند صفر باشد.");
            if (string.IsNullOrWhiteSpace(reason))
                throw new InvalidOperationException("علت تعدیل موجودی را وارد کنید.");

            var product = _products.FirstOrDefault(item => item.Id == productId && item.IsActive)
                ?? throw new InvalidOperationException("کالا پیدا نشد.");
            var newOnHand = product.StockOnHand + quantityChange;
            if (newOnHand < 0)
                throw new InvalidOperationException("موجودی کالا نمی‌تواند منفی شود.");

            decimal amount;
            decimal newAverageCost = product.AverageCost;
            List<JournalLine> lines;

            if (quantityChange > 0)
            {
                if (unitCost <= 0)
                    throw new InvalidOperationException("برای افزایش موجودی، بهای واحد باید بیشتر از صفر باشد.");
                amount = quantityChange * unitCost;
                newAverageCost = ((product.StockOnHand * product.AverageCost) + amount) / newOnHand;
                lines = new List<JournalLine>
                {
                    MakeLine("1201", "", amount, 0, "افزایش موجودی کالا"),
                    MakeLine("3101", "", 0, amount, "ثبت موجودی افتتاحیه/تعدیل")
                };
            }
            else
            {
                amount = Math.Abs(quantityChange) * product.AverageCost;
                lines = new List<JournalLine>
                {
                    MakeLine("6101", "", amount, 0, "کسری یا ضایعات کالا"),
                    MakeLine("1201", "", 0, amount, "کاهش موجودی کالا")
                };
            }

            var journal = NewJournal(date, reason.Trim(), "تعدیل موجودی", lines);
            Commit("stock.adjusted", new PostedStockAdjustment
            {
                StockDelta = new StockDelta
                {
                    ProductId = product.Id,
                    NewOnHand = newOnHand,
                    NewAverageCost = newAverageCost
                },
                Journal = journal
            });
        }
    }

    public IReadOnlyList<ContactBalance> GetContactBalances()
    {
        lock (_gate)
        {
            var lines = _journalEntries.SelectMany(entry => entry.Lines).ToArray();
            return _contacts.Where(contact => contact.IsActive).OrderBy(contact => contact.Name)
                .Select(contact => new ContactBalance
                {
                    Contact = contact,
                    Receivable = lines.Where(line =>
                        line.ContactId == contact.Id && line.AccountCode == "1101")
                        .Sum(line => line.Debit - line.Credit),
                    Payable = lines.Where(line =>
                        line.ContactId == contact.Id && line.AccountCode == "2101")
                        .Sum(line => line.Credit - line.Debit)
                }).ToArray();
        }
    }

    public IReadOnlyList<TrialBalanceRow> GetTrialBalance()
    {
        lock (_gate)
        {
            var lines = _journalEntries.SelectMany(entry => entry.Lines).ToArray();
            return Chart.Select(account =>
            {
                var accountLines = lines.Where(line => line.AccountCode == account.Code).ToArray();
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
            var balances = GetContactBalances();
            var month = DateTime.Today.ToString("yyyy-MM", CultureInfo.InvariantCulture);
            var revenue = GetAccountBalanceUnsafe("4101");
            var cost = GetAccountBalanceUnsafe("5101");
            var expenses = GetAccountBalanceUnsafe("6101");

            return new DashboardSummary
            {
                CashAndBank = GetAccountBalanceUnsafe("1001") + GetAccountBalanceUnsafe("1002"),
                Receivables = balances.Sum(item => item.Receivable),
                Payables = balances.Sum(item => item.Payable),
                InventoryValue = GetAccountBalanceUnsafe("1201"),
                SalesThisMonth = _invoices.Where(item => item.Kind == InvoiceKind.Sales &&
                    item.Date.StartsWith(month, StringComparison.Ordinal)).Sum(item => item.Total),
                PurchasesThisMonth = _invoices.Where(item => item.Kind == InvoiceKind.Purchase &&
                    item.Date.StartsWith(month, StringComparison.Ordinal)).Sum(item => item.Total),
                Revenue = revenue,
                CostOfSales = cost,
                GeneralExpenses = expenses,
                NetProfit = revenue - cost - expenses,
                ContactCount = _contacts.Count(item => item.IsActive),
                ProductCount = _products.Count(item => item.IsActive),
                UnpaidInvoiceCount = _invoices.Count(item => MakeInvoiceSummary(item).Remaining > 0)
            };
        }
    }

    private InvoiceSummary MakeInvoiceSummary(Invoice invoice)
    {
        var paid = _payments.Where(item => item.InvoiceId == invoice.Id).Sum(item => item.Amount);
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
        var lines = _journalEntries.SelectMany(entry => entry.Lines)
            .Where(line => line.AccountCode == accountCode);
        var debit = lines.Sum(line => line.Debit);
        var credit = lines.Sum(line => line.Credit);
        return account.NormalDebit ? debit - credit : credit - debit;
    }

    private JournalLine MakeLine(
        string accountCode, string? contactId, decimal debit, decimal credit, string description)
    {
        var account = Chart.FirstOrDefault(item => item.Code == accountCode)
            ?? throw new InvalidOperationException("کد حساب در سرفصل‌های پایه وجود ندارد.");

        var contactName = "";
        if (accountCode is "1101" or "2101")
        {
            var contact = _contacts.FirstOrDefault(item => item.Id == contactId && item.IsActive)
                ?? throw new InvalidOperationException("برای حساب دریافتنی/پرداختنی باید طرف‌حساب انتخاب شود.");
            contactName = contact.Name;
        }

        return new JournalLine
        {
            AccountCode = account.Code,
            AccountName = account.Name,
            ContactId = contactId ?? "",
            ContactName = contactName,
            Debit = debit,
            Credit = credit,
            Description = description
        };
    }

    private JournalEntry NewJournal(
        string date, string description, string source, List<JournalLine> lines)
    {
        var debit = lines.Sum(item => item.Debit);
        var credit = lines.Sum(item => item.Credit);
        if (debit != credit)
            throw new InvalidOperationException("سند تراز نیست.");

        return new JournalEntry
        {
            Id = Guid.NewGuid().ToString("N"),
            Number = $"س-{_journalEntries.Count + 1:D6}",
            Date = date,
            Description = description,
            Source = source,
            Lines = lines,
            TotalDebit = debit,
            TotalCredit = credit
        };
    }

    private void Commit(string kind, object payload)
    {
        var json = JsonSerializer.Serialize(payload, JsonOptions);
        var item = _store.Append(kind, json);
        Apply(item);
    }

    private void Apply(AccountingEvent item)
    {
        switch (item.Kind)
        {
            case "contact.saved":
            {
                var contact = Deserialize<Contact>(item.Payload);
                Upsert(_contacts, contact, value => value.Id);
                _store.SaveContact(contact);
                break;
            }
            case "product.saved":
            {
                var product = Deserialize<Product>(item.Payload);
                Upsert(_products, product, value => value.Id);
                _store.SaveProduct(product);
                break;
            }
            case "invoice.posted":
            {
                var posted = Deserialize<PostedInvoice>(item.Payload);
                Upsert(_invoices, posted.Invoice, value => value.Id);
                Upsert(_journalEntries, posted.Journal, value => value.Id);
                _store.SaveInvoice(posted.Invoice);
                _store.SaveJournal(posted.Journal);
                ApplyStockDeltas(posted.StockDeltas);
                break;
            }
            case "payment.posted":
            {
                var posted = Deserialize<PostedPayment>(item.Payload);
                Upsert(_payments, posted.Payment, value => value.Id);
                Upsert(_journalEntries, posted.Journal, value => value.Id);
                _store.SavePayment(posted.Payment);
                _store.SaveJournal(posted.Journal);
                break;
            }
            case "journal.posted":
            {
                var journal = Deserialize<JournalEntry>(item.Payload);
                Upsert(_journalEntries, journal, value => value.Id);
                _store.SaveJournal(journal);
                break;
            }
            case "stock.adjusted":
            {
                var posted = Deserialize<PostedStockAdjustment>(item.Payload);
                ApplyStockDeltas(new[] { posted.StockDelta });
                Upsert(_journalEntries, posted.Journal, value => value.Id);
                _store.SaveJournal(posted.Journal);
                break;
            }
        }
    }

    private void ApplyStockDeltas(IEnumerable<StockDelta> deltas)
    {
        foreach (var delta in deltas)
        {
            var product = _products.FirstOrDefault(item => item.Id == delta.ProductId);
            if (product is null) continue;
            product.StockOnHand = delta.NewOnHand;
            product.AverageCost = delta.NewAverageCost;
            _store.SaveProduct(product);
        }
    }

    private static T Deserialize<T>(string payload) =>
        JsonSerializer.Deserialize<T>(payload, JsonOptions)
        ?? throw new InvalidDataException($"رویداد حسابداری از نوع {typeof(T).Name} قابل بازیابی نیست.");

    private static void Upsert<T>(List<T> list, T value, Func<T, string> keySelector)
    {
        var key = keySelector(value);
        var index = list.FindIndex(item => keySelector(item) == key);
        if (index < 0) list.Add(value);
        else list[index] = value;
    }

    private static void ValidateDate(string date)
    {
        if (!DateTime.TryParseExact(date, "yyyy-MM-dd",
            CultureInfo.InvariantCulture, DateTimeStyles.None, out _))
            throw new InvalidOperationException("تاریخ باید معتبر باشد.");
    }
}
