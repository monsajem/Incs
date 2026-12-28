using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using System.Reflection;
using System.Runtime.CompilerServices;
using System.Threading;

namespace Monsajem_Incs.Collection.Array.Base
{
    /// <summary>
    /// Creates expression-backed IQueryable instances over Monsajem arrays.
    /// Existing IArray and IPointerArray APIs remain unchanged.
    /// </summary>
    public static class ArrayQueryableExtensions
    {
        public static IQueryable<ArrayType> AsQueryable<ArrayType>(
            this IArray<ArrayType> Source)
        {
            if (Source == null)
                throw new ArgumentNullException(nameof(Source));

            return Create<ArrayType>(_ => Source);
        }

        public static IQueryable<ArrayType> AsQueryable<ArrayType>(
            this IPointerArray<ArrayType> Source)
        {
            if (Source == null)
                throw new ArgumentNullException(nameof(Source));

            return Create<ArrayType>(_ => Source);
        }

        internal static IQueryable<ArrayType> Create<ArrayType>(
            Func<Expression, IEnumerable<ArrayType>> SourceFactory)
        {
            if (SourceFactory == null)
                throw new ArgumentNullException(nameof(SourceFactory));

            var Provider = new MonsajemQueryProvider<ArrayType>(SourceFactory);
            return new MonsajemQueryable<ArrayType>(Provider, null);
        }
    }

    internal sealed class MonsajemQueryable<ArrayType> :
        IOrderedQueryable<ArrayType>
    {
        public MonsajemQueryable(
            IQueryProvider Provider,
            Expression QueryExpression)
        {
            this.Provider = Provider ?? throw new ArgumentNullException(nameof(Provider));
            Expression = QueryExpression ?? System.Linq.Expressions.Expression.Constant(this);
        }

        public Type ElementType => typeof(ArrayType);

        public Expression Expression { get; }

        public IQueryProvider Provider { get; }

        public IEnumerator<ArrayType> GetEnumerator()
        {
            return Provider.Execute<IEnumerable<ArrayType>>(Expression).GetEnumerator();
        }

        System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator()
        {
            return GetEnumerator();
        }
    }

    /// <summary>
    /// Executes Queryable expression trees as composed Enumerable pipelines.
    /// </summary>
    internal sealed class MonsajemQueryProvider<SourceType> : IQueryProvider
    {
        private readonly Func<Expression, IEnumerable<SourceType>> SourceFactory;

        // A normal dictionary keyed by Expression would retain every ad-hoc
        // query for as long as the root provider lives. Weak expression keys
        // allow one-off query trees and their compiled delegates to be collected.
        private readonly ConditionalWeakTable<
            Expression,
            ConcurrentDictionary<Type, Lazy<Delegate>>> CompiledQueries = new();

        public MonsajemQueryProvider(
            Func<Expression, IEnumerable<SourceType>> SourceFactory)
        {
            this.SourceFactory = SourceFactory ??
                throw new ArgumentNullException(nameof(SourceFactory));
        }

        public IQueryable CreateQuery(Expression Expression)
        {
            if (Expression == null)
                throw new ArgumentNullException(nameof(Expression));

            var ElementType = GetElementType(Expression.Type);
            var QueryType = typeof(MonsajemQueryable<>).MakeGenericType(ElementType);

            return (IQueryable)Activator.CreateInstance(
                QueryType,
                BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic,
                binder: null,
                args: new object[] { this, Expression },
                culture: null);
        }

        public IQueryable<ResultType> CreateQuery<ResultType>(Expression Expression)
        {
            if (Expression == null)
                throw new ArgumentNullException(nameof(Expression));

            return new MonsajemQueryable<ResultType>(this, Expression);
        }

        public object Execute(Expression Expression)
        {
            return ExecuteCore<object>(Expression);
        }

        public ResultType Execute<ResultType>(Expression Expression)
        {
            return ExecuteCore<ResultType>(Expression);
        }

        private ResultType ExecuteCore<ResultType>(Expression QueryExpression)
        {
            if (QueryExpression == null)
                throw new ArgumentNullException(nameof(QueryExpression));

            var Cache = CompiledQueries.GetValue(
                QueryExpression,
                _ => new ConcurrentDictionary<Type, Lazy<Delegate>>());

            var Compiled = Cache.GetOrAdd(
                typeof(ResultType),
                _ => new Lazy<Delegate>(
                    () => CompileQuery<ResultType>(QueryExpression),
                    LazyThreadSafetyMode.ExecutionAndPublication));

            return ((Func<ResultType>)Compiled.Value)();
        }

        private Func<ResultType> CompileQuery<ResultType>(Expression QueryExpression)
        {
            var Visitor = new QueryableToEnumerableVisitor<SourceType>(
                this,
                SourceFactory,
                QueryExpression);

            var Body = Visitor.Visit(QueryExpression);
            if (Body.Type != typeof(ResultType))
                Body = System.Linq.Expressions.Expression.Convert(
                    Body,
                    typeof(ResultType));

            return System.Linq.Expressions.Expression
                .Lambda<Func<ResultType>>(Body)
                .Compile();
        }

        private static Type GetElementType(Type QueryType)
        {
            if (QueryType.IsGenericType)
            {
                var Definition = QueryType.GetGenericTypeDefinition();
                if (Definition == typeof(IQueryable<>) ||
                    Definition == typeof(IOrderedQueryable<>))
                    return QueryType.GetGenericArguments()[0];
            }

            foreach (var Interface in QueryType.GetInterfaces())
            {
                if (Interface.IsGenericType)
                {
                    var Definition = Interface.GetGenericTypeDefinition();
                    if (Definition == typeof(IQueryable<>) ||
                        Definition == typeof(IOrderedQueryable<>))
                        return Interface.GetGenericArguments()[0];
                }
            }

            throw new ArgumentException(
                $"The expression type '{QueryType}' is not an IQueryable type.",
                nameof(QueryType));
        }
    }

    internal sealed class QueryableToEnumerableVisitor<SourceType> : ExpressionVisitor
    {
        private readonly IQueryProvider Provider;
        private readonly Func<Expression, IEnumerable<SourceType>> SourceFactory;
        private readonly Expression QueryExpression;

        public QueryableToEnumerableVisitor(
            IQueryProvider Provider,
            Func<Expression, IEnumerable<SourceType>> SourceFactory,
            Expression QueryExpression)
        {
            this.Provider = Provider;
            this.SourceFactory = SourceFactory;
            this.QueryExpression = QueryExpression;
        }

        protected override Expression VisitConstant(ConstantExpression Node)
        {
            if (Node.Value is IQueryable Query &&
                ReferenceEquals(Query.Provider, Provider) &&
                Query.Expression is ConstantExpression Root &&
                ReferenceEquals(Root.Value, Query))
            {
                return System.Linq.Expressions.Expression.Invoke(
                    System.Linq.Expressions.Expression.Constant(SourceFactory),
                    System.Linq.Expressions.Expression.Constant(
                        QueryExpression,
                        typeof(Expression)));
            }

            return base.VisitConstant(Node);
        }

        protected override Expression VisitMethodCall(MethodCallExpression Node)
        {
            if (Node.Method.DeclaringType != typeof(Queryable))
                return base.VisitMethodCall(Node);

            // AsQueryable wraps an IEnumerable in an EnumerableQuery. It has
            // no Enumerable counterpart, and retaining the call is important
            // when a projection intentionally returns IQueryable<T>.
            if (Node.Method.Name == nameof(Queryable.AsQueryable))
                return base.VisitMethodCall(Node);

            var Arguments = new Expression[Node.Arguments.Count];

            for (int i = 0; i < Arguments.Length; i++)
            {
                var Argument = Node.Arguments[i];

                // Queryable receives Expression<Func<...>> (a quoted lambda),
                // while Enumerable receives Func<...>.
                if (Argument.NodeType == ExpressionType.Quote)
                    Argument = ((UnaryExpression)Argument).Operand;

                Arguments[i] = Visit(Argument);
            }

            var EnumerableMethod = FindEnumerableMethod(Node.Method, Arguments);
            return System.Linq.Expressions.Expression.Call(
                EnumerableMethod,
                Arguments);
        }

        private static MethodInfo FindEnumerableMethod(
            MethodInfo QueryableMethod,
            Expression[] Arguments)
        {
            var GenericArguments = QueryableMethod.IsGenericMethod
                ? QueryableMethod.GetGenericArguments()
                : Type.EmptyTypes;

            foreach (var CandidateDefinition in typeof(Enumerable).GetMethods(
                BindingFlags.Public | BindingFlags.Static))
            {
                if (CandidateDefinition.Name != QueryableMethod.Name)
                    continue;

                var CandidateParameters = CandidateDefinition.GetParameters();
                if (CandidateParameters.Length != Arguments.Length)
                    continue;

                MethodInfo Candidate = CandidateDefinition;

                if (CandidateDefinition.IsGenericMethodDefinition)
                {
                    if (GenericArguments.Length !=
                        CandidateDefinition.GetGenericArguments().Length)
                        continue;

                    try
                    {
                        Candidate = CandidateDefinition.MakeGenericMethod(GenericArguments);
                    }
                    catch (ArgumentException)
                    {
                        continue;
                    }
                }
                else if (GenericArguments.Length != 0)
                {
                    continue;
                }

                var Parameters = Candidate.GetParameters();
                var IsMatch = true;

                for (int i = 0; i < Parameters.Length; i++)
                {
                    if (!Parameters[i].ParameterType.IsAssignableFrom(Arguments[i].Type))
                    {
                        IsMatch = false;
                        break;
                    }
                }

                if (IsMatch)
                    return Candidate;
            }

            throw new NotSupportedException(
                $"Queryable operator '{QueryableMethod}' has no compatible Enumerable implementation.");
        }
    }
}
