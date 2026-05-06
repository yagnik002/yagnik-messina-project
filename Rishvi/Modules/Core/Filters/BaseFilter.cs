using System.Reflection;

namespace Rishvi.Modules.Core.Filters;

/// <summary>
/// Provides a base class for filtering a query.
/// </summary>
/// <typeparam name="TEntity"></typeparam>
/// <typeparam name="TDto"></typeparam>
public abstract class BaseFilter<TEntity, TDto>
    where TEntity : class
    where TDto : class
{
    protected IQueryable<TEntity> Query;
    protected TDto Dto;

    protected BaseFilter(
        IQueryable<TEntity> query,
        TDto dto)
    {
        Query = query;
        Dto = dto;
    }

    /// <summary>
    /// Filters the query based on the DTO properties.
    /// </summary>
    /// <returns></returns>
    public IQueryable<TEntity> FilteredQuery()
    {
        if (Dto == null)
        {
            return Query;
        }

        var filterMethodInfo = GetType().GetMethods(BindingFlags.Instance | BindingFlags.NonPublic);
        var dtoProperties = typeof(TDto).GetProperties();

        // from base class properties
        var ignoreProperties = new[] { "Action", "Ids", "Page", "Size", "SortColumn", "SortType" };

        foreach (var propertyInfo in dtoProperties.Where(w => !ignoreProperties.Contains(w.Name)))
        {
            var typePassed = false;

            if (propertyInfo.PropertyType == typeof(string))
            {
                typePassed = StringMethodCall(propertyInfo);
            }
            else if (propertyInfo.PropertyType == typeof(int?) ||
                     propertyInfo.PropertyType == typeof(Guid?) ||
                     propertyInfo.PropertyType == typeof(decimal?) ||
                     propertyInfo.PropertyType == typeof(bool?) ||
                     IsNullableEnum(propertyInfo.PropertyType) ||
                     propertyInfo.PropertyType == typeof(DateTime?) ||
                     propertyInfo.PropertyType == typeof(List<int?>))
            {
                typePassed = NullableMethodCall(propertyInfo);
            }

            if (!typePassed)
            {
                continue;
            }

            var method = filterMethodInfo.FirstOrDefault(w => w.Name == propertyInfo.Name);

            if (method != null)
            {
                method.Invoke(this, null);
            }
        }

        return Query;
    }

    /// <summary>
    /// Calls the method for the string property.
    /// </summary>
    /// <param name="propertyInfo"></param>
    /// <returns></returns>
    private bool StringMethodCall(PropertyInfo propertyInfo)
    {
        var value = Convert.ToString(propertyInfo.GetValue(Dto, null));

        return !string.IsNullOrEmpty(value);
    }

    /// <summary>
    /// Calls the method for the nullable property.
    /// </summary>
    /// <param name="propertyInfo"></param>
    /// <returns></returns>
    private bool NullableMethodCall(PropertyInfo propertyInfo)
    {
        var value = propertyInfo.GetValue(Dto, null);

        return value != null;
    }

    /// <summary>
    /// Determines if the property is a nullable enum.
    /// </summary>
    /// <param name="t"></param>
    /// <returns></returns>
    private static bool IsNullableEnum(Type t)
    {
        var u = Nullable.GetUnderlyingType(t);

        return (u != null) && u.IsEnum;
    }
}
