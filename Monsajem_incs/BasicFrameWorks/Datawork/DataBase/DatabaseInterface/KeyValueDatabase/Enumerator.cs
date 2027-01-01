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
            private int Occurrence;


            public ValueInfo Current
            {
                get => Parent.GetItemAtKeyOccurrence(Keys[Position], Occurrence);
            }

            object IEnumerator.Current => Current;

            public void Dispose()
            {
            }

            public bool MoveNext()
            {
                var PreviousPosition = Position;
                Position++;
                if (Position >= Keys.Length)
                    return false;

                if (PreviousPosition >= 0 &&
                    Keys[PreviousPosition].CompareTo(Keys[Position]) == 0)
                    Occurrence++;
                else
                    Occurrence = 0;

                return true;
            }

            public void Reset()
            {
                Position = -1;
                Occurrence = 0;
            }
        }
    }
}
