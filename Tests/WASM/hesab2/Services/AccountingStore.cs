using Monsajem_Incs.Database.Stream;

namespace Hesab2.Services;

// Public fields are intentionally used because the Monsajem serializer supports
// field-based records directly. Payload contains a versionable JSON domain event.
public sealed class AccountingEvent
{
    public long Id;
    public string Kind = "";
    public string Payload = "";
    public string CreatedUtc = "";
}

public sealed class AccountingStore : IDisposable
{
    private readonly object _gate = new();
    private readonly FileStream _stream;
    private readonly StreamTable<AccountingEvent, long> _table;
    private readonly string _filePath;
    private long _lastId;

    public AccountingStore(string dataDirectory)
    {
        Directory.CreateDirectory(dataDirectory);
        _filePath = Path.Combine(dataDirectory, "accounting.events");
        _stream = new FileStream(
            _filePath, FileMode.OpenOrCreate, FileAccess.ReadWrite, FileShare.Read);

        _stream.Position = 0;
        _table = new StreamTable<AccountingEvent, long>(
            "Hesab2AccountingEvents", _stream, item => item.Id, IsUpdateAble: false);

        foreach (var item in _table)
            _lastId = Math.Max(_lastId, item.Value.Id);
    }

    public AccountingEvent Append(string kind, string payload)
    {
        lock (_gate)
        {
            var item = new AccountingEvent
            {
                Id = checked(_lastId + 1),
                Kind = kind,
                Payload = payload,
                CreatedUtc = DateTime.UtcNow.ToString("O")
            };

            _table.Insert(item);
            _stream.Flush(true);
            _lastId = item.Id;
            return item;
        }
    }

    public IReadOnlyList<AccountingEvent> ReadAll()
    {
        lock (_gate)
            return _table.Select(item => item.Value).ToArray();
    }

    public byte[] ReadBackup()
    {
        lock (_gate)
        {
            _stream.Flush(true);
            return File.ReadAllBytes(_filePath);
        }
    }

    public void Dispose()
    {
        lock (_gate)
        {
            _stream.Flush(true);
            _stream.Dispose();
        }
    }
}
