using System.Linq.Expressions;

namespace Homework.Linq.Core;

public static class ProductExpressions
{
    public static Func<Product, bool> BuildFuncFilter(string category, decimal min, decimal max) =>
        p => p.IsActive && p.Category == category && p.Price >= min && p.Price <= max;

    public static Expression<Func<Product, bool>> ByCategory(string category) => p => p.Category == category;
    public static Expression<Func<Product, bool>> ByPriceRange(decimal min, decimal max) => p => p.Price >= min && p.Price <= max;
    public static Expression<Func<Product, bool>> OnlyActive() => p => p.IsActive;
}

public static class ExpressionExtensions
{
    public static Expression<Func<T, bool>> AndAlso<T>(this Expression<Func<T, bool>> left, Expression<Func<T, bool>> right)
    {
        var parameter = Expression.Parameter(typeof(T), "x");
        var leftBody = new ReplaceParameterVisitor(left.Parameters[0], parameter).Visit(left.Body)!;
        var rightBody = new ReplaceParameterVisitor(right.Parameters[0], parameter).Visit(right.Body)!;
        return Expression.Lambda<Func<T, bool>>(Expression.AndAlso(leftBody, rightBody), parameter);
    }

    private sealed class ReplaceParameterVisitor(ParameterExpression source, ParameterExpression target) : ExpressionVisitor
    {
        protected override Expression VisitParameter(ParameterExpression node) => node == source ? target : base.VisitParameter(node);
    }
}
