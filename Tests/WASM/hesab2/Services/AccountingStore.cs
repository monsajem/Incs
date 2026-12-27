using System.IO.Compression;
using System.Text.Json;
using Hesab2.Models;
using Monsajem_Incs.Database.Base;
using Monsajem_Incs.Database.DirectoryTable;

namespace Hesab2.Services;

// The database serializer works with public fields. JSON payloads keep the
// application model independent from the storage record layout.
public sealed class DatabaseRecord<T>
{
    public string Id = "";
    public string Json = "";
}

public sealed class AccountingEvent
{
    public long Id;
    public string Kind = "";
    public string Payload = "";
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

    // Persistent Monsajem Table providers. Table<TValue,TKey> is the common
    // database contract; DirectoryTable is the persistent file provider.
    private readonly Table<DatabaseRecord<Contact>, string> _contacts;
    private readonly Table<DatabaseRecord<Product>, string> _products;
    private readonly Table<DatabaseRecord<Invoice>, string> _invoices;
    private readonly Table<DatabaseRecord<Payment>, string> _payments;
    private readonly Table<DatabaseRecord<JournalEntry>, string> _journals;
    private readonly Table<AccountingEvent, long> _events;
    private long _lastEventId;

    public AccountingStore(string dataDirectory)
    {
        _dataDirectory = Path.GetFullPath(dataDirectory);
        Directory.CreateDirectory(_dataDirectory);

        _contacts = OpenTable<DatabaseRecord<Contact>>("Contacts", item => item.Id);
        _products = OpenTable<DatabaseRecord<Product>>("Products", item => item.Id);
        _invoices = OpenTable<DatabaseRecord<Invoice>>("Invoices", item => item.Id);
        _payments = OpenTable<DatabaseRecord<Payment>>("Payments", item => item.Id);
        _journals = OpenTable<DatabaseRecord<JournalEntry>>("JournalEntries", item => item.Id);
        _events = OpenTable<AccountingEvent>("AuditEvents", item => item.Id);
        _lastEventId = _events.Select(item => item.Value.Id).DefaultIfEmpty(0L).Max();
    }

    private Table<TRecord, string> OpenTable<TRecord>(
        string name,
        Func<TRecord, string> getKey)
    {
        var path = Path.Combine(_dataDirectory, name);
        Directory.CreateDirectory(path);
        return new DirectoryTable<TRecord, string>(path, getKey, IsUpdateAble: false);
    }

    public AccountingEvent Append(string kind, string payload)
    {
        lock (_gate)
        {
            var item = new AccountingEvent
            {
                Id = checked(++_lastEventId),
                Kind = kind,
                Payload = payload,
                CreatedUtc = DateTime.UtcNow.ToString("O")
            };
            _events.Insert(item);
            return item;
        }
    }

    public IReadOnlyList<AccountingEvent> ReadAll()
    {
        lock (_gate)
            return _events.Select(item => item.Value).ToArray();
    }

    public void SaveContact(Contact value) => Save(_contacts, value.Id, value);
    public void SaveProduct(Product value) => Save(_products, value.Id, value);
    public void SaveInvoice(Invoice value) => Save(_invoices, value.Id, value);
    public void SavePayment(Payment value) => Save(_payments, value.Id, value);
    public void SaveJournal(JournalEntry value) => Save(_journals, value.Id, value);

    public IReadOnlyList<Contact> ReadContacts() => Read<Contact>(_contacts);
    public IReadOnlyList<Product> ReadProducts() => Read<Product>(_products);
    public IReadOnlyList<Invoice> ReadInvoices() => Read<Invoice>(_invoices);
    public IReadOnlyList<Payment> ReadPayments() => Read<Payment>(_payments);
    public IReadOnlyList<JournalEntry> ReadJournals() => Read<JournalEntry>(_journals);

    private void Save<T>(
        Table<DatabaseRecord<T>, string> table,
        string id,
        T value)
    {
        if (string.IsNullOrWhiteSpace(id))
            throw new InvalidOperationException("Database record key cannot be empty.");

        lock (_gate)
        {
            var record = new DatabaseRecord<T>
            {
                Id = id,
                Json = JsonSerializer.Serialize(value, JsonOptions)
            };

            var existing = table.GetItemOrDefaultItem(id);
            if (existing is null)
                table.Insert(record);
            else
                table.Update(id, current =>
                {
                    current.Json = record.Json;
                    return current;
                });
        }
    }

    private static IReadOnlyList<T> Read<T>(
        Table<DatabaseRecord<T>, string> table)
    {
        return table
            .Select(item => JsonSerializer.Deserialize<T>(item.Value.Json, JsonOptions)
                ?? throw new InvalidDataException($"Cannot deserialize {typeof(T).Name}."))
            .ToArray();
    }

    public byte[] ReadBackup()
    {
        lock (_gate)
        {
            // Export through the public Table API. DirectoryTable keeps its
            // data streams open, so copying its raw files while the app runs
            // is not a portable backup strategy.
            var snapshot = new
            {
                SchemaVersion = 1,
                ExportedUtc = DateTime.UtcNow.ToString("O"),
                Contacts = Read<Contact>(_contacts),
                Products = Read<Product>(_products),
                Invoices = Read<Invoice>(_invoices),
                Payments = Read<Payment>(_payments),
                Journals = Read<JournalEntry>(_journals),
                Events = _events.Select(item => item.Value).ToArray()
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
