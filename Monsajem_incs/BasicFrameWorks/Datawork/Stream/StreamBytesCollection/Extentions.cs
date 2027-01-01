using Monsajem_Incs.Collection.Array.BTreeBased;
using Monsajem_Incs.Serialization;
using System;

namespace Monsajem_Incs.Collection
{
    public partial class StreamCollection
    {
        public override void Clear()
        {
            this.Stream.SetLength(0);
            this.Stream.SetHeader(BitConverter.GetBytes(0));
            this.Keys = new Array<Data>();
            this.GapsByFrom = new Array<DataByForm>();
            this.GapsByLen = new Array<DataByLen>();
            this.GapsByTo = new Array<DataByTo>();
            this.Length = 0;
        }
    }
}
