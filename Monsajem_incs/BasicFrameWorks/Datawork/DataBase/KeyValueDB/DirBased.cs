using Monsajem_Incs.Collection.Array.Base;
using Monsajem_Incs.Serialization;
using System;
using System.Collections;
using System.Collections.Generic;
using System.IO;
using System.Linq;

namespace Monsajem_Incs.Database.KeyValue.DirBased
{
    public class FileDictionary<KeyType, ValueType> :
        Collection.IDictionary<KeyType, ValueType>
    {
        private readonly string Dir;
        [Serialization.NonSerialized]
        private Collection.Array.Base.IArray<KeyType> _Keys;

        public FileDictionary(string Dir)
        {
            this.Dir = Dir;
            _ = Directory.CreateDirectory(Dir);

            var DirInfo = new DirectoryInfo(Dir);
            // BinarySearch and BinaryInsert require the in-memory key index to be sorted.
            var Files = DirInfo.GetFiles()
                .Select(file => DeserializeKey(file.Name))
                .OrderBy(key => key)
                .ToArray();

            _Keys = new Collection.Array.TreeBased.Array<KeyType>(Files);
        }

        // New names use a prefix that cannot occur in the legacy Base64 alphabet.
        // Hex is case-insensitive-safe on Windows, unlike Base64.
        private static string SerializeKey(KeyType key) =>
            "!" + Convert.ToHexString(key.Serialize());

        private static string SerializeLegacyKey(KeyType key) =>
            Convert.ToBase64String(key.Serialize()).Replace('/', '_');

        private static KeyType DeserializeKey(string fileName)
        {
            if (fileName.StartsWith("!", StringComparison.Ordinal))
                return Convert.FromHexString(fileName.Substring(1)).Deserialize<KeyType>();

            // Keep existing Base64-backed tables readable.
            return Convert.FromBase64String(fileName.Replace('_', '/')).Deserialize<KeyType>();
        }

        private string GetNewValuePath(KeyType key) =>
            Path.Combine(Dir, SerializeKey(key));

        private string GetLegacyValuePath(KeyType key) =>
            Path.Combine(Dir, SerializeLegacyKey(key));

        private string GetValuePath(KeyType key)
        {
            var newPath = GetNewValuePath(key);
            if (File.Exists(newPath))
                return newPath;

            var legacyPath = GetLegacyValuePath(key);
            return File.Exists(legacyPath) ? legacyPath : newPath;
        }

        public ValueType this[KeyType Key]
        {
            get => File.ReadAllBytes(GetValuePath(Key)).Deserialize<ValueType>();
            set => File.WriteAllBytes(GetValuePath(Key), value.Serialize());
        }

        public ValueType this[int Position]
        {
            get => this[Keys[Position]];
            set => this[Keys[Position]] = value;
        }

        public IArray<KeyType> Keys { get => _Keys; set => _Keys = value; }

        public int Count => Keys.Length;

        public void Add(KeyType key, ValueType value)
        {
            if (Keys.BinarySearch(key).Index > -1)
                throw new Exception("Value Is Exist");

            _ = Keys.BinaryInsert(key);
            try
            {
                // Always write new records with the collision-safe format.
                // Do not fall back to a legacy filename here: another legacy key
                // may map to the same Windows path after case folding.
                File.WriteAllBytes(GetNewValuePath(key), value.Serialize());
            }
            catch
            {
                _ = Keys.BinaryDelete(key);
                throw;
            }
        }

        public bool ContainKey(KeyType Key)
        {
            return Keys.BinarySearch(Key).Index > -1;
        }

        public bool Remove(KeyType key)
        {
            if (Keys.BinaryDelete(key).Index > -1)
            {
                File.Delete(GetValuePath(key));
                return true;
            }
            return false;
        }

        public bool TryGetValue(KeyType key, out ValueType value)
        {
            if (Keys.BinarySearch(key).Index > -1)
            {
                value = this[key];
                return true;
            }

            value = default;
            return false;
        }

        public IEnumerator<KeyValuePair<KeyType, ValueType>> GetEnumerator()
        {
            throw new NotImplementedException();
        }

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }

    public class Table<ValueType, KeyType> :
        Base.Table<ValueType, KeyType>
        where KeyType : IComparable<KeyType>
    {
        public Table(string Dir,
            Func<ValueType, KeyType> GetKey, bool IsUpdatAble) :
            base(
                bytes => File.WriteAllBytes(Path.Combine(Dir, "K"), bytes),
                () =>
                {
                    var path = Path.Combine(Dir, "K");
                    return File.Exists(path) ? File.ReadAllBytes(path) : null;
                },
                new FileDictionary<KeyType, (ValueType, ulong)>(Path.Combine(Dir, "V")),
                GetKey,
                IsUpdatAble)
        {
            TableName = new DirectoryInfo(Dir).Name;
        }
    }
}