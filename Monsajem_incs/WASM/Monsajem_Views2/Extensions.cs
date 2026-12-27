using Monsajem_Incs.Database.Base;

namespace Monsajem_Incs.Views2
{
    /// <summary>Short entry point for creating a fluent table view.</summary>
    public static class TableViewExtensions
    {
        public static TableView<ValueType, KeyType> MakeSimpleView<ValueType, KeyType>(
            this Table<ValueType, KeyType> table)
            where KeyType : System.IComparable<KeyType>
            => new TableView<ValueType, KeyType>(table);
    }
}
