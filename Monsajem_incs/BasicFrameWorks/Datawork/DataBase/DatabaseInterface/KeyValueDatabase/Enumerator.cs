using System.Collections;
using System.Collections.Generic;

namespace Monsajem_Incs.Database.Base
{
    public partial class Table<ValueType, KeyType> :
        IEnumerable<Table<ValueType, KeyType>.ValueInfo>
    {
        public IEnumerator<ValueInfo> GetEnumerator()
        {
            return new Enumerator(this);
        }

        IEnumerator IEnumerable.GetEnumerator()
        {
            return new Enumerator(this);
        }

        private class Enumerator :
            IEnumerator<ValueInfo>
        {
            public Enumerator(Table<ValueType, KeyType> parent)
            {
                Parent = parent;
                Keys = parent.KeysInfo.Keys.ToArray();
            }

            private Table<ValueType, KeyType> Parent;
            private KeyType[] Keys;
            private int Position = -1;


            public ValueInfo Current
            {
                get
                {
                    var Occurrence = 0;
                    for (int i = Position - 1; i >= 0; i--)
                    {
                        if (Keys[i].CompareTo(Keys[Position]) != 0)
                            break;
                        Occurrence++;
                    }
                    return Parent.GetItemAtKeyOccurrence(Keys[Position], Occurrence);
                }
            }

            object IEnumerator.Current => Current;

            public void Dispose()
            {
            }

            public bool MoveNext()
            {
                Position++;
                return Position < Keys.Length;
            }

            public void Reset()
            {
                Position = -1;
            }
        }
    }
}
