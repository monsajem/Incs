using Monsajem_Incs.Collection.Array.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;

namespace Monsajem_Incs.Database.Base
{
    public partial class Table<ValueType, KeyType>
        where KeyType : IComparable<KeyType>
    {
        /// <summary>
        /// Creates a deferred IQueryable over ValueInfo records, preserving
        /// the element type exposed by the table's existing IEnumerable API.
        /// </summary>
        public IQueryable<ValueInfo> AsQueryable()
        {
            EnsureQueryableSourceSupported();

            return ArrayQueryableExtensions.Create<ValueInfo>(
                _ => EnumerateQueryInfos());
        }

        /// <summary>
        /// Creates a deferred IQueryable over the table values rather than
        /// the ValueInfo objects exposed by the table's existing enumerator.
        /// </summary>
        public IQueryable<ValueType> AsValueQueryable()
        {
            EnsureQueryableSourceSupported();

            return ArrayQueryableExtensions.Create<ValueType>(
                _ => EnumerateQueryValues());
        }

        /// <summary>
        /// Creates a deferred IQueryable and may use a range seek on the
        /// primary index. KeySelector must describe the same key as GetKey.
        /// Only a single-root, pure key-range predicate with literal bounds
        /// is eligible; all other queries use normal table enumeration.
        /// </summary>
        public IQueryable<ValueType> AsQueryable(
            Expression<Func<ValueType, KeyType>> KeySelector)
        {
            if (KeySelector == null)
                throw new ArgumentNullException(nameof(KeySelector));

            EnsureQueryableSourceSupported();

            // The root query is captured so the optimizer can distinguish it
            // from other IQueryable sources in joins and nested expressions.
            IQueryable<ValueType> RootQuery = null;

            var Query = ArrayQueryableExtensions.Create<ValueType>(
                QueryExpression => CreateIndexedQuerySource(
                    QueryExpression,
                    KeySelector,
                    RootQuery));

            RootQuery = Query;
            return Query;
        }

        private void EnsureQueryableSourceSupported()
        {
            // MakeKey creates another sorted key array over the same
            // BasicActions.Items collection. Its key positions are not
            // mapped back to primary-record positions, so Table.GetItem and
            // the existing enumerator cannot safely materialize those rows.
            // A PartOfTable can be nested, so inspect its ultimate parent too.
            var Source = this;
            while (Source is PartOfTable<ValueType, KeyType> Part &&
                Part.Parent != null)
                Source = Part.Parent;

            if (Source.KeyPos != 0)
                throw new NotSupportedException(
                    "IQueryable enumeration of a secondary-key table is not supported because it has no primary-record position map.");
        }

        private IEnumerable<ValueInfo> EnumerateQueryInfos()
        {
            foreach (var Item in this)
                yield return Item;
        }

        private IEnumerable<ValueType> EnumerateQueryValues()
        {
            foreach (var Item in this)
                yield return Item.Value;
        }

        private IEnumerable<ValueType> CreateIndexedQuerySource(
            Expression QueryExpression,
            Expression<Func<ValueType, KeyType>> KeySelector,
            IQueryable<ValueType> RootQuery)
        {
            if (!TryGetIndexedKeys(
                QueryExpression,
                KeySelector,
                RootQuery,
                out var Keys))
                return EnumerateQueryValues();

            return EnumerateQueryValues(Keys);
        }

        private IEnumerable<ValueType> EnumerateQueryValues(KeyType[] Keys)
        {
            for (int i = 0; i < Keys.Length; i++)
                yield return GetItem(Keys[i]).Value;
        }

        private bool TryGetIndexedKeys(
            Expression QueryExpression,
            Expression<Func<ValueType, KeyType>> KeySelector,
            IQueryable<ValueType> RootQuery,
            out KeyType[] ResultKeys)
        {
            ResultKeys = Array.Empty<KeyType>();

            // Secondary-index tables share the base Items collection but do
            // not expose a primary-record position map.
            if (KeyPos != 0 || RootQuery == null)
                return false;

            // The same root may occur more than once (for example a self-join).
            // Applying one root occurrence's bounds to all occurrences changes
            // query results, so only optimize a unique root reference.
            var RootCounter = new RootQueryReferenceCounter(RootQuery);
            RootCounter.Visit(QueryExpression);
            if (RootCounter.Count != 1)
                return false;

            if (!IsSimpleMemberPath(
                RemoveConversions(KeySelector.Body),
                KeySelector.Parameters[0]))
                return false;

            var Predicate = FindRootWhere(QueryExpression, RootQuery);
            if (Predicate == null ||
                Predicate.Parameters.Count != 1 ||
                Predicate.Parameters[0].Type != typeof(ValueType))
                return false;

            var Comparer = System.Collections.Generic.Comparer<KeyType>.Default;
            var Bounds = new QueryKeyBounds();

            // Every predicate leaf must be a supported comparison against the
            // indexed member. We do not extract just one part of a mixed
            // predicate: doing so could skip side effects or exceptions from
            // the remaining terms.
            if (!TryExtractQueryBounds(
                Predicate.Body,
                Predicate.Parameters[0],
                KeySelector.Parameters[0],
                KeySelector.Body,
                Comparer,
                ref Bounds))
                return false;

            lock (this)
            {
                var Keys = KeysInfo.Keys;

                if (!ReferenceEquals(Keys.Comparer, Comparer))
                    return false;

                var From = Bounds.HasLower
                    ? LowerBound(Keys, Bounds.Lower, Bounds.LowerInclusive, Comparer)
                    : 0;

                var To = Bounds.HasUpper
                    ? UpperBound(Keys, Bounds.Upper, Bounds.UpperInclusive, Comparer)
                    : Keys.Length;

                if (To < From)
                    To = From;

                ResultKeys = new KeyType[To - From];
                for (int i = 0; i < ResultKeys.Length; i++)
                    ResultKeys[i] = Keys[From + i];
            }

            return true;
        }

        private static LambdaExpression FindRootWhere(
            Expression QueryExpression,
            IQueryable<ValueType> RootQuery)
        {
            if (!(QueryExpression is MethodCallExpression Call) ||
                Call.Method.DeclaringType != typeof(Queryable) ||
                Call.Arguments.Count == 0)
                return null;

            if (Call.Method.Name == nameof(Queryable.Where) &&
                IsRootQuery(Call.Arguments[0], RootQuery))
            {
                var PredicateExpression = Call.Arguments[1];
                if (PredicateExpression.NodeType == ExpressionType.Quote)
                    PredicateExpression = ((UnaryExpression)PredicateExpression).Operand;
                return PredicateExpression as LambdaExpression;
            }

            // Only follow the first/source argument. Searching inner arguments
            // could mistakenly apply another table's predicate to this table.
            return FindRootWhere(Call.Arguments[0], RootQuery);
        }

        private static bool IsRootQuery(
            Expression Source,
            IQueryable<ValueType> RootQuery)
        {
            return Source is ConstantExpression Constant &&
                ReferenceEquals(Constant.Value, RootQuery);
        }

        private struct QueryKeyBounds
        {
            public bool HasLower;
            public KeyType Lower;
            public bool LowerInclusive;

            public bool HasUpper;
            public KeyType Upper;
            public bool UpperInclusive;
        }

        private static bool TryExtractQueryBounds(
            Expression Body,
            ParameterExpression PredicateParameter,
            ParameterExpression SelectorParameter,
            Expression SelectorBody,
            IComparer<KeyType> Comparer,
            ref QueryKeyBounds Bounds)
        {
            if (Body is BinaryExpression And &&
                And.NodeType == ExpressionType.AndAlso)
            {
                var LeftFound = TryExtractQueryBounds(
                    And.Left,
                    PredicateParameter,
                    SelectorParameter,
                    SelectorBody,
                    Comparer,
                    ref Bounds);

                var RightFound = TryExtractQueryBounds(
                    And.Right,
                    PredicateParameter,
                    SelectorParameter,
                    SelectorBody,
                    Comparer,
                    ref Bounds);

                return LeftFound && RightFound;
            }

            if (!(Body is BinaryExpression Comparison) ||
                Comparison.Method != null)
                return false;

            var LeftIsKey = IsKeyExpression(
                Comparison.Left,
                PredicateParameter,
                SelectorParameter,
                SelectorBody);

            var RightIsKey = IsKeyExpression(
                Comparison.Right,
                PredicateParameter,
                SelectorParameter,
                SelectorBody);

            if (LeftIsKey == RightIsKey)
                return false;

            var ValueExpression = LeftIsKey
                ? Comparison.Right
                : Comparison.Left;

            if (!TryReadLiteralKeyValue(ValueExpression, out var Value))
                return false;

            var Operation = Comparison.NodeType;
            if (RightIsKey)
                Operation = ReverseComparison(Operation);

            switch (Operation)
            {
                case ExpressionType.Equal:
                    SetLowerBound(ref Bounds, Value, true, Comparer);
                    SetUpperBound(ref Bounds, Value, true, Comparer);
                    return true;

                case ExpressionType.GreaterThan:
                    SetLowerBound(ref Bounds, Value, false, Comparer);
                    return true;

                case ExpressionType.GreaterThanOrEqual:
                    SetLowerBound(ref Bounds, Value, true, Comparer);
                    return true;

                case ExpressionType.LessThan:
                    SetUpperBound(ref Bounds, Value, false, Comparer);
                    return true;

                case ExpressionType.LessThanOrEqual:
                    SetUpperBound(ref Bounds, Value, true, Comparer);
                    return true;

                default:
                    return false;
            }
        }

        private static ExpressionType ReverseComparison(ExpressionType Operation)
        {
            switch (Operation)
            {
                case ExpressionType.GreaterThan:
                    return ExpressionType.LessThan;
                case ExpressionType.GreaterThanOrEqual:
                    return ExpressionType.LessThanOrEqual;
                case ExpressionType.LessThan:
                    return ExpressionType.GreaterThan;
                case ExpressionType.LessThanOrEqual:
                    return ExpressionType.GreaterThanOrEqual;
                default:
                    return Operation;
            }
        }

        private static void SetLowerBound(
            ref QueryKeyBounds Bounds,
            KeyType Value,
            bool Inclusive,
            IComparer<KeyType> Comparer)
        {
            if (!Bounds.HasLower)
            {
                Bounds.HasLower = true;
                Bounds.Lower = Value;
                Bounds.LowerInclusive = Inclusive;
                return;
            }

            var Compare = Comparer.Compare(Value, Bounds.Lower);
            if (Compare > 0 || (Compare == 0 && !Inclusive && Bounds.LowerInclusive))
            {
                Bounds.Lower = Value;
                Bounds.LowerInclusive = Inclusive;
            }
        }

        private static void SetUpperBound(
            ref QueryKeyBounds Bounds,
            KeyType Value,
            bool Inclusive,
            IComparer<KeyType> Comparer)
        {
            if (!Bounds.HasUpper)
            {
                Bounds.HasUpper = true;
                Bounds.Upper = Value;
                Bounds.UpperInclusive = Inclusive;
                return;
            }

            var Compare = Comparer.Compare(Value, Bounds.Upper);
            if (Compare < 0 || (Compare == 0 && !Inclusive && Bounds.UpperInclusive))
            {
                Bounds.Upper = Value;
                Bounds.UpperInclusive = Inclusive;
            }
        }

        private static bool IsKeyExpression(
            Expression Candidate,
            ParameterExpression PredicateParameter,
            ParameterExpression SelectorParameter,
            Expression SelectorBody)
        {
            Candidate = new ReplaceParameterVisitor(
                PredicateParameter,
                SelectorParameter).Visit(Candidate);

            return ExpressionsAreEqual(Candidate, SelectorBody);
        }

        private static bool IsSimpleMemberPath(
            Expression Value,
            ParameterExpression Parameter)
        {
            // Only a direct instance field is eligible for range pushdown.
            // Properties may execute arbitrary getter code (including side
            // effects or exceptions), and nested member paths may dereference
            // null intermediate objects. Skipping rows would then change the
            // observable behavior of the original Where predicate.
            return Value is MemberExpression Member &&
                Member.Member is FieldInfo &&
                ReferenceEquals(Member.Expression, Parameter);
        }

        private static Expression RemoveConversions(Expression Value)
        {
            while (Value is UnaryExpression Unary &&
                Unary.Method == null &&
                (Unary.NodeType == ExpressionType.Convert ||
                 Unary.NodeType == ExpressionType.ConvertChecked))
                Value = Unary.Operand;

            return Value;
        }

        private static bool ExpressionsAreEqual(Expression Left, Expression Right)
        {
            if (ReferenceEquals(Left, Right))
                return true;

            if (Left == null || Right == null ||
                Left.NodeType != Right.NodeType ||
                Left.Type != Right.Type)
                return false;

            if (Left is ParameterExpression LeftParameter &&
                Right is ParameterExpression RightParameter)
                return ReferenceEquals(LeftParameter, RightParameter);

            if (Left is MemberExpression LeftMember &&
                Right is MemberExpression RightMember)
            {
                return LeftMember.Member == RightMember.Member &&
                    ExpressionsAreEqual(LeftMember.Expression, RightMember.Expression);
            }

            return false;
        }

        private static bool TryReadLiteralKeyValue(
            Expression ValueExpression,
            out KeyType Value)
        {
            Value = default;

            // Captured variables, property getters, and method calls are not
            // constants. Reading them while planning the index range would
            // freeze a value that the original LINQ predicate may read later.
            var Literal = RemoveConversions(ValueExpression);
            if (!(Literal is ConstantExpression))
                return false;

            try
            {
                var Convert = Expression.Convert(ValueExpression, typeof(KeyType));
                Value = Expression.Lambda<Func<KeyType>>(Convert).Compile()();
                return true;
            }
            catch
            {
                return false;
            }
        }

        private static int LowerBound(
            IArray<KeyType> Keys,
            KeyType Value,
            bool Inclusive,
            IComparer<KeyType> Comparer)
        {
            var Low = 0;
            var High = Keys.Length;

            while (Low < High)
            {
                var Middle = Low + ((High - Low) / 2);
                var Compare = Comparer.Compare(Keys[Middle], Value);

                if (Compare < 0 || (!Inclusive && Compare == 0))
                    Low = Middle + 1;
                else
                    High = Middle;
            }

            return Low;
        }

        private static int UpperBound(
            IArray<KeyType> Keys,
            KeyType Value,
            bool Inclusive,
            IComparer<KeyType> Comparer)
        {
            var Low = 0;
            var High = Keys.Length;

            while (Low < High)
            {
                var Middle = Low + ((High - Low) / 2);
                var Compare = Comparer.Compare(Keys[Middle], Value);

                if (Compare < 0 || (Inclusive && Compare == 0))
                    Low = Middle + 1;
                else
                    High = Middle;
            }

            return Low;
        }

        private sealed class RootQueryReferenceCounter : ExpressionVisitor
        {
            private readonly IQueryable<ValueType> RootQuery;

            public RootQueryReferenceCounter(IQueryable<ValueType> RootQuery)
            {
                this.RootQuery = RootQuery;
            }

            public int Count { get; private set; }

            protected override Expression VisitConstant(ConstantExpression Node)
            {
                if (ReferenceEquals(Node.Value, RootQuery))
                    Count++;

                return Node;
            }
        }

        private sealed class ReplaceParameterVisitor : ExpressionVisitor
        {
            private readonly ParameterExpression Source;
            private readonly ParameterExpression Target;

            public ReplaceParameterVisitor(
                ParameterExpression Source,
                ParameterExpression Target)
            {
                this.Source = Source;
                this.Target = Target;
            }

            protected override Expression VisitParameter(ParameterExpression Node)
            {
                return ReferenceEquals(Node, Source) ? Target : Node;
            }
        }
    }
}
