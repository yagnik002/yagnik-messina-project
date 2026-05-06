using System.Linq.Expressions;
using System.Reflection;

namespace Rishvi.Modules.Core.Extensions;

/// <summary>
/// Provides extension methods for the <see cref="IQueryable{T}"/> interface.
/// </summary>
public static class QueryableExtensions
{
    /// <summary>
    /// Returns a paged result of the queryable.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="queryable"></param>
    /// <param name="pageIndex"></param>
    /// <param name="pageSize"></param>
    /// <returns></returns>
    public static IQueryable<T> ToPaged<T>(this IQueryable<T> queryable, int pageIndex, int pageSize)
    {
        return queryable.Skip((pageIndex - 1) * pageSize).Take(pageSize);
    }

    /// <summary>
    /// Gets the property info for the specified object type and property name.
    /// </summary>
    /// <param name="objType"></param>
    /// <param name="name"></param>
    /// <returns></returns>
    /// <exception cref="ArgumentException"></exception>
    private static PropertyInfo GetPropertyInfo(Type objType, string name)
    {
        var properties = objType.GetProperties();
        var matchedProperty = properties.FirstOrDefault(p => p.Name == name);

        return matchedProperty == null
            ? throw new ArgumentException($"{nameof(name)} is invalid", nameof(name))
            : matchedProperty;
    }

    /// <summary>
    /// Gets the order expression for the specified object type and property info.
    /// </summary>
    /// <param name="objType"></param>
    /// <param name="pi"></param>
    /// <returns></returns>
    private static LambdaExpression GetOrderExpression(Type objType, PropertyInfo pi)
    {
        var paramExpr = Expression.Parameter(objType);
        var propAccess = Expression.PropertyOrField(paramExpr, pi.Name);

        return Expression.Lambda(propAccess, paramExpr);
    }

    /// <summary>
    /// Orders the queryable by the specified property name.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="query"></param>
    /// <param name="name"></param>
    /// <returns></returns>
    public static IEnumerable<T> OrderBy<T>(this IEnumerable<T> query, string name)
    {
        var propInfo = GetPropertyInfo(typeof(T), name);
        var expr = GetOrderExpression(typeof(T), propInfo);

        var method = typeof(Enumerable)
            .GetMethods()
            .FirstOrDefault(m => m.Name == "OrderBy" && m.GetParameters().Length == 2);

        var genericMethod = method.MakeGenericMethod(typeof(T), propInfo.PropertyType);

        return (IEnumerable<T>)genericMethod.Invoke(null, [query, expr.Compile()]);
    }

    /// <summary>
    /// Orders the queryable by the specified property name.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="query"></param>
    /// <param name="name"></param>
    /// <returns></returns>
    public static IQueryable<T> OrderBy<T>(this IQueryable<T> query, string name)
    {
        var propInfo = GetPropertyInfo(typeof(T), name);
        var expr = GetOrderExpression(typeof(T), propInfo);

        var method = typeof(Queryable)
            .GetMethods()
            .FirstOrDefault(m => m.Name == "OrderBy" && m.GetParameters().Length == 2);

        var genericMethod = method.MakeGenericMethod(typeof(T), propInfo.PropertyType);

        return (IQueryable<T>)genericMethod.Invoke(null, [query, expr]);
    }

    /// <summary>
    /// Orders the queryable by the specified property name in descending order.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="query"></param>
    /// <param name="name"></param>
    /// <returns></returns>
    public static IEnumerable<T> OrderByDescending<T>(this IEnumerable<T> query, string name)
    {
        var propInfo = GetPropertyInfo(typeof(T), name);
        var expr = GetOrderExpression(typeof(T), propInfo);

        var method = typeof(Enumerable)
            .GetMethods()
            .FirstOrDefault(m => m.Name == "OrderByDescending" && m.GetParameters().Length == 2);

        var genericMethod = method.MakeGenericMethod(typeof(T), propInfo.PropertyType);

        return (IEnumerable<T>)genericMethod.Invoke(null, [query, expr.Compile()]);
    }

    /// <summary>
    /// Orders the queryable by the specified property name in descending order.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="query"></param>
    /// <param name="name"></param>
    /// <returns></returns>
    public static IQueryable<T> OrderByDescending<T>(this IQueryable<T> query, string name)
    {
        var propInfo = GetPropertyInfo(typeof(T), name);
        var expr = GetOrderExpression(typeof(T), propInfo);

        var method = typeof(Queryable)
            .GetMethods()
            .FirstOrDefault(m => m.Name == "OrderByDescending" && m.GetParameters().Length == 2);

        var genericMethod = method.MakeGenericMethod(typeof(T), propInfo.PropertyType);

        return (IQueryable<T>)genericMethod.Invoke(null, [query, expr]);
    }

    /// <summary>
    /// Excepts the specified items from the other items based on the specified key.
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <typeparam name="TKey"></typeparam>
    /// <param name="items"></param>
    /// <param name="other"></param>
    /// <param name="getKey"></param>
    /// <returns></returns>
    public static IEnumerable<T> Except<T, TKey>(
        this IEnumerable<T> items,
        IEnumerable<T> other,
        Func<T, TKey> getKey)
    {
        return
            from item in items
            join otherItem in other
            on getKey(item)
                equals getKey(otherItem) into tempItems
            from temp in tempItems.DefaultIfEmpty()
            where ReferenceEquals(null, temp) || temp.Equals(default(T))
            select item;
    }
}
