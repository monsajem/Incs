using Monsajem_Incs.Collection.Array.Base;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;

namespace Monsajem_Incs.Database.Base
{
    public partial class Table<ValueType, KeyType>
        where KeyType : IComparable<KeyType>
    {
        /// <summary>
        /// Creates a deferred IQueryable over the values of this table.
        /// The table's existing ValueInfo and IEnumerable APIs are not changed.
        /// </summary>
        public IQueryable<ValueType> AsQueryable()
        {
            return ArrayQueryableExtensions.Create<ValueType>(
                _ => EnumerateQueryValues());
        }

        /// <summary>
        /// Creates a deferred IQueryable and enables range seeks when the
        /// supplied selector exactly describes this table's primary key.
        /// The original GetKey Func is not inspected or replaced.
        /// </summary>
        public IQueryable<ValueType> AsQueryable(
            Expression<Func<ValueType, KeyType>> KeySelector)
        {
            if (KeySelector == null)
                throw new ArgumentNullException(nameof(KeySelector));

            return ArrayQueryableExtensions.Create<ValueType>(
                QueryExpression => CreateIndexedQuerySource(QueryExpression, KeySelector));
        }

        private IEnumerable<ValueType> EnumerateQueryValues()
        {
            foreach (var Item in this)
                yield return Item.Value;
        }

        private IEnumerable<ValueType> CreateIndexedQuerySource(
            Expression QueryExpression,
            Expression<Func<ValueType, KeyType>> KeySelector)
        {
            if (!TryGetIndexedKeys(QueryExpression, KeySelector, out var Keys))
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
            out KeyType[] ResultKeys)
        {
            ResultKeys = Array.Empty<KeyType>();

            // The primary key is position-aligned with BasicActions.Items.
            // Secondary-index tables currently share Items without a
            // primary-record position map, so they must use the safe scan path.
            if (KeyPos != 0)
                return false;

            var Predicate = FindRootWhere(QueryExpression);
            if (Predicate == null ||
                Predicate.Parameters.Count != 1 ||
                Predicate.Parameters[0].Type != typeof(ValueType))
                return false;

            var Comparer = System.Collections.Generic.Comparer<KeyType>.Default;
            var Bounds = new QueryKeyBounds();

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

                // Only use the index when its ordering matches the operators
                // understood by this optimizer.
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

        private static LambdaExpression FindRootWhere(Expression QueryExpression)
        {
            if (!(QueryExpression is MethodCallExpression Call) ||
                Call.Method.DeclaringType != typeof(Queryable) ||
                Call.Arguments.Count == 0)
                return null;

            if (Call.Method.Name == nameof(Queryable.Where) &&
                IsRootQuery(Call.Arguments[0]))
            {
                var PredicateExpression = Call.Arguments[1];
                if (PredicateExpression.NodeType == ExpressionType.Quote)
                    PredicateExpression = ((UnaryExpression)PredicateExpression).Operand;
                return PredicateExpression as LambdaExpression;
            }

            // Walk towards the root. Only a Where directly over the root is
            // pushed into the index scan; this never moves a predicate across
            // Skip, Take, Select, or another operator.
            return FindRootWhere(Call.Arguments[0]);
        }

        private static bool IsRootQuery(Expression Source)
        {
            if (!(Source is ConstantExpression Constant) ||
                !(Constant.Value is IQueryable Query))
                return false;

            return Query.Expression is ConstantExpression Root &&
                ReferenceEquals(Root.Value, Query);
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

                return LeftFound || RightFound;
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

            if (!TryReadKeyValue(ValueExpression, PredicateParameter, out var Value))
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

            Candidate = RemoveConversions(Candidate);
            SelectorBody = RemoveConversions(SelectorBody);

            return ExpressionsAreEqual(Candidate, SelectorBody);
        }

        private static Expression RemoveConversions(Expression Value)
        {
            while (Value is UnaryExpression Unary &&
                (Unary.NodeType == ExpressionType.Convert ||
                 Unary.NodeType == ExpressionType.ConvertChecked ||
                 Unary.NodeType == ExpressionType.TypeAs))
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

            if (Left is UnaryExpression LeftUnary &&
                Right is UnaryExpression RightUnary)
            {
                return LeftUnary.Method == RightUnary.Method &&
                    ExpressionsAreEqual(LeftUnary.Operand, RightUnary.Operand);
            }

            if (Left is BinaryExpression LeftBinary &&
                Right is BinaryExpression RightBinary)
            {
                return LeftBinary.Method == RightBinary.Method &&
                    ExpressionsAreEqual(LeftBinary.Left, RightBinary.Left) &&
                    ExpressionsAreEqual(LeftBinary.Right, RightBinary.Right);
            }

            if (Left is ConstantExpression LeftConstant &&
                Right is ConstantExpression RightConstant)
                return object.Equals(LeftConstant.Value, RightConstant.Value);

            return Left.ToString() == Right.ToString();
        }

        private static bool TryReadKeyValue(
            Expression ValueExpression,
            ParameterExpression PredicateParameter,
            out KeyType Value)
        {
            Value = default;

            var Finder = new ParameterFinder(PredicateParameter);
            Finder.Visit(ValueExpression);
            if (Finder.Found)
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

        private sealed class ParameterFinder : ExpressionVisitor
        {
            private readonly ParameterExpression Parameter;

            public ParameterFinder(ParameterExpression Parameter)
            {
                this.Parameter = Parameter;
            }

            public bool Found { get; private set; }

            protected override Expression VisitParameter(ParameterExpression Node)
            {
                if (ReferenceEquals(Node, Parameter))
                    Found = true;

                return Node;
            }
        }
    }
}
