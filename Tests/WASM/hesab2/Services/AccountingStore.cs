using System.IO.Compression;
using System.Text.Json;
using Hesab2.Models;
using Monsajem_Incs.Database.Base;
using Monsajem_Incs.Database.DirectoryTable;

namespace Hesab2.Services;

public sealed class AccountingEvent
{
    public long Id;
    public string Kind = "";
    public string EntityId = "";
    public string Summary = "";
    public string CreatedUtc = "";
}

public sealed class AccountingStore
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        IncludeFields = true,
        PropertyNameCaseInsensitive = true
    };

    private readonly object _gate = new();
    private readonly string _dataDirectory;
    private long _lastAuditId;

    // Shared by service mutations, audit writes and backup snapshots.
    internal object SyncRoot => _gate;

    public Table<Contact, string> Contacts { get; }
    public Table<Product, string> Products { get; }
    public Table<Invoice, string> Invoices { get; }
    public Table<InvoiceLine, string> InvoiceLines { get; }
    public Table<Payment, string> Payments { get; }
    public Table<JournalEntry, string> JournalEntries { get; }
    public Table<JournalLine, string> JournalLines { get; }
    public Table<AccountingEvent, long> AuditEvents { get; }

    public AccountingStore(string dataDirectory)
    {
        // Keep the previous JSON-wrapper tables untouched. The relational
        // schema has a separate root because DirectoryTable records now have
        // their final domain types instead of DatabaseRecord<T> wrappers.
        _dataDirectory = Path.Combine(Path.GetFullPath(dataDirectory), "RelationalV2");
        Directory.CreateDirectory(_dataDirectory);

        Contacts = OpenTable<Contact, string>("Contacts", item => item.Id);
        Products = OpenTable<Product, string>("Products", item => item.Id);
        Invoices = OpenTable<Invoice, string>("Invoices", item => item.Id);
        InvoiceLines = OpenTable<InvoiceLine, string>("InvoiceLines", item => item.Id);
        Payments = OpenTable<Payment, string>("Payments", item => item.Id);
        JournalEntries = OpenTable<JournalEntry, string>("JournalEntries", item => item.Id);
        JournalLines = OpenTable<JournalLine, string>("JournalLines", item => item.Id);
        AuditEvents = OpenTable<AccountingEvent, long>("AuditEvents", item => item.Id);

        ConfigureRelations();
        _lastAuditId = ReadValues(AuditEvents).Select(item => item.Id).DefaultIfEmpty(0L).Max();
    }

    private Table<TRecord, TKey> OpenTable<TRecord, TKey>(
        string name,
        Func<TRecord, TKey> getKey)
        where TKey : IComparable<TKey>
    {
        var path = Path.Combine(_dataDirectory, name);
        Directory.CreateDirectory(path);
        return new DirectoryTable<TRecord, TKey>(path, getKey, IsUpdateAble: false);
    }

    private void ConfigureRelations()
    {
        // Contact (one) -> invoices (many).
        var invoiceContact = Invoices.Relation<Contact, string>(item => item.Contact);
        var contactInvoices = Contacts.Relation<Invoice, string>(item => item.Invoices);
        (invoiceContact, contactInvoices).Join();

        // Invoice (one) -> invoice lines (many).
        var lineInvoice = InvoiceLines.Relation<Invoice, string>(
            item => item.Invoice,
            info => info.IsChild = true);
        var invoiceLines = Invoices.Relation<InvoiceLine, string>(item => item.Lines);
        (lineInvoice, invoiceLines).Join();

        // Product (one) -> invoice lines (many).
        var lineProduct = InvoiceLines.Relation<Product, string>(item => item.Product);
        var productLines = Products.Relation<InvoiceLine, string>(item => item.InvoiceLines);
        (lineProduct, productLines).Join();

        // Invoice (one) -> payments (many).
        var paymentInvoice = Payments.Relation<Invoice, string>(item => item.Invoice);
        var invoicePayments = Invoices.Relation<Payment, string>(item => item.Payments);
        (paymentInvoice, invoicePayments).Join();

        // Journal entry (one) -> journal lines (many).
        var lineJournal = JournalLines.Relation<JournalEntry, string>(
            item => item.Journal,
            info => info.IsChild = true);
        var journalLines = JournalEntries.Relation<JournalLine, string>(item => item.Lines);
        (lineJournal, journalLines).Join();

        // Each invoice/payment can own its generated journal entries.
        var journalInvoice = JournalEntries.Relation<Invoice, string>(item => item.Invoice);
        var invoiceJournals = Invoices.Relation<JournalEntry, string>(item => item.JournalEntries);
        (journalInvoice, invoiceJournals).Join();

        var journalPayment = JournalEntries.Relation<Payment, string>(item => item.Payment);
        var paymentJournals = Payments.Relation<JournalEntry, string>(item => item.JournalEntries);
        (journalPayment, paymentJournals).Join();

        // A journal line may optionally belong to a customer/supplier ledger.
        var lineContact = JournalLines.Relation<Contact, string>(item => item.Contact);
        var contactJournalLines = Contacts.Relation<JournalLine, string>(item => item.JournalLines);
        (lineContact, contactJournalLines).Join();
    }

    public void AddAudit(string kind, string entityId, string summary)
    {
        lock (_gate)
        {
            AuditEvents.Insert(new AccountingEvent
            {
                Id = checked(++_lastAuditId),
                Kind = kind,
                EntityId = entityId ?? "",
                Summary = summary ?? "",
                CreatedUtc = DateTime.UtcNow.ToString("O")
            });
        }
    }

    public IReadOnlyList<AccountingEvent> ReadAll()
    {
        lock (_gate)
            return ReadValues(AuditEvents);
    }

    private static T[] ReadValues<T, TKey>(Table<T, TKey> table)
        where TKey : IComparable<TKey>
        => table.Select(item => item.Value).ToArray();

    public byte[] ReadBackup()
    {
        lock (_gate)
        {
            // Export a key-based snapshot rather than serializing relation
            // objects. RelationItem.Array/PartOfTable.Parent are runtime links
            // and would otherwise introduce cyclic object graphs.
            var contacts = ReadValues(Contacts).Select(item => new
            {
                item.Id, item.Code, item.Name, item.Kind, item.Phone,
                item.Address, item.Notes, item.IsActive
            }).ToArray();

            var products = ReadValues(Products).Select(item => new
            {
                item.Id, item.Code, item.Name, item.Unit, item.PurchasePrice,
                item.SalePrice, item.StockOnHand, item.AverageCost, item.IsActive
            }).ToArray();

            var invoices = ReadValues(Invoices).Select(invoice => new
            {
                invoice.Id,
                invoice.Number,
                invoice.Kind,
                ContactId = invoice.Contact.Key?.ToString(),
                invoice.Date,
                invoice.Notes,
                invoice.Subtotal,
                invoice.Discount,
                invoice.Total,
                Lines = invoice.Lines.Select(row =>
                {
                    var line = row.Value;
                    return new
                    {
                        line.Id,
                        ProductId = line.Product.Key?.ToString(),
                        line.Quantity,
                        line.UnitPrice,
                        line.Discount,
                        line.CostUnitPrice,
                        line.Total
                    };
                }).ToArray()
            }).ToArray();

            var payments = ReadValues(Payments).Select(payment => new
            {
                payment.Id,
                payment.Number,
                InvoiceId = payment.Invoice.Key?.ToString(),
                payment.Date,
                payment.Method,
                payment.Amount,
                payment.Reference
            }).ToArray();

            var journals = ReadValues(JournalEntries).Select(journal => new
            {
                journal.Id,
                journal.Number,
                journal.Date,
                journal.Description,
                journal.Source,
                journal.TotalDebit,
                journal.TotalCredit,
                InvoiceId = journal.Invoice.Key?.ToString(),
                PaymentId = journal.Payment.Key?.ToString(),
                Lines = journal.Lines.Select(row =>
                {
                    var line = row.Value;
                    return new
                    {
                        line.Id,
                        line.AccountCode,
                        ContactId = line.Contact.Key?.ToString(),
                        line.Debit,
                        line.Credit,
                        line.Description
                    };
                }).ToArray()
            }).ToArray();

            var snapshot = new
            {
                SchemaVersion = 2,
                StorageModel = "Monsajem Relation / PartOfTable",
                ExportedUtc = DateTime.UtcNow.ToString("O"),
                Contacts = contacts,
                Products = products,
                Invoices = invoices,
                Payments = payments,
                Journals = journals,
                AuditEvents = ReadAll()
            };

            var json = JsonSerializer.SerializeToUtf8Bytes(snapshot, JsonOptions);
            using var memory = new MemoryStream();
            using (var archive = new ZipArchive(memory, ZipArchiveMode.Create, leaveOpen: true))
            {
                var entry = archive.CreateEntry("hesab2-backup.json", CompressionLevel.Optimal);
                using var target = entry.Open();
                target.Write(json);
            }
            return memory.ToArray();
        }
    }
}
