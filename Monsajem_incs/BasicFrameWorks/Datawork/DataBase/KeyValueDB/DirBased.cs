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
        private string Dir;
        [Serialization.NonSerialized]
        private Collection.Array.Base.IArray<KeyType> _Keys;
        public FileDictionary(string Dir)
        {
            this.Dir = Dir + "\\";
            _ = System.IO.Directory.CreateDirectory(Dir);
            var DirInfo = new DirectoryInfo(Dir);
            var Files = DirInfo.GetFiles().Select(
                (c) => DeserializeKey(c.Name)).ToArray();
            _Keys = new Collection.Array.TreeBased.Array<KeyType>(Files);
        }

        // Standard Base64 contains '/' which is a path separator on Windows.
        // '_' is not part of the standard Base64 alphabet, so this substitution is reversible.
        private static string SerializeKey(KeyType key) =>
            System.Convert.ToBase64String(key.Serialize()).Replace('/', '_');

        private static KeyType DeserializeKey(string fileName) =>
            System.Convert.FromBase64String(fileName.Replace('_', '/')).Deserialize<KeyType>();

        private string GetValuePath(KeyType key) => Dir + SerializeKey(key);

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
            this[key] = value;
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
            base((b) => File.WriteAllBytes(Dir + "\\K", b),
                 () => File.Exists(Dir + "\\K") ? File.ReadAllBytes(Dir + "\\K") : null,
                 new FileDictionary<KeyType, (ValueType, ulong)>(Dir + "\\V"), GetKey, IsUpdatAble)
        {
            TableName = new DirectoryInfo(Dir).Name;
        }
    }
}
