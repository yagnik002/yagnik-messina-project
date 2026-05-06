using Rishvi.Modules.DatabaseForms.Models;

namespace Rishvi.Modules.DatabaseForms.ListOrders;

/// <summary>
/// Represents a list order for DatabaseForm entities.
/// </summary>
/// <remarks>
/// This class inherits from <see cref="BaseListOrder{T}"/> and provides functionality to order DatabaseForm entities.
/// </remarks>
public class DatabaseFormListOrder : BaseListOrder<DatabaseForm>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DatabaseFormListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of DatabaseForm entities.</param>
    /// <param name="dto">The filter data transfer object.</param>
    public DatabaseFormListOrder(IQueryable<DatabaseForm> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by the SKU property of DatabaseForm.
    /// </summary>
    internal void SKU()
    {
        Query = OrderBy(t => t.SKU);
    }

    /// <summary>
    /// Orders the query by the StudioName property of DatabaseForm.
    /// </summary>
    internal void StudioName()
    {
        Query = OrderBy(t => t.StudioForm.Studio.BrandName);
    }

    /// <summary>
    /// Orders the query by the DatabaseFormTitle property of DatabaseForm.
    /// </summary>
    internal void DatabaseFormTitle()
    {
        Query = OrderBy(t => t.DatabaseFormTitle);
    }

    /// <summary>
    /// Orders the query by the Gender property of DatabaseForm.
    /// </summary>
    internal void Gender()
    {
        Query = OrderBy(t => t.Gender.BrandName);
    }

    /// <summary>
    /// Orders the query by the Quantity property of DatabaseForm.
    /// </summary>
    internal void Qty()
    {
        Query = OrderBy(t => t.Quantity);
    }

    /// <summary>
    /// Orders the query by the Category property of DatabaseForm.
    /// </summary>
    internal void Category()
    {
        Query = OrderBy(t => t.Category.BrandName);
    }

    /// <summary>
    /// Orders the query by the ConditionName property of DatabaseForm.
    /// </summary>
    internal void ConditionName()
    {
        Query = OrderBy(t => t.Condition.BrandName);
    }

    /// <summary>
    /// Orders the query by the User property of DatabaseForm.
    /// </summary>
    internal void User()
    {
        Query = OrderBy(t => t.User.Name);
    }

    /// <summary>
    /// Orders the query by the IsImportToLinnworks property of DatabaseForm.
    /// </summary>
    internal void IsImportToLinnworks()
    {
        Query = OrderBy(t => t.IsImportToLinnworks);
    }

    /// <summary>
    /// Orders the query by the CreatedAt property of DatabaseForm.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }

    /// <summary>
    /// Orders the query by the Price property of DatabaseForm.
    /// </summary>
    internal void Price()
    {
        Query = OrderBy(t => t.Price);
    }
}
