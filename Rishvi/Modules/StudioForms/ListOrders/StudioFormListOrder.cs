using Rishvi.Modules.StudioForms.Models;

namespace Rishvi.Modules.StudioForms.ListOrders;

/// <summary>
/// Represents a list order for StudioForm entities.
/// </summary>
public class StudioFormListOrder : BaseListOrder<StudioForm>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StudioFormListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of StudioForm entities.</param>
    /// <param name="dto">The filter data transfer object.</param>
    public StudioFormListOrder(IQueryable<StudioForm> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by SKU.
    /// </summary>
    internal void SKU()
    {
        Query = OrderBy(t => t.SKU);
    }

    /// <summary>
    /// Orders the query by Studio Name.
    /// </summary>
    internal void StudioName()
    {
        Query = OrderBy(t => t.Studio.BrandName);
    }

    /// <summary>
    /// Orders the query by Gender.
    /// </summary>
    internal void Gender()
    {
        Query = OrderBy(t => t.Gender);
    }

    /// <summary>
    /// Orders the query by Consignment ID.
    /// </summary>
    internal void ConsignmentId()
    {
        Query = OrderBy(t => t.ConsignmentId);
    }

    /// <summary>
    /// Orders the query by UPC.
    /// </summary>
    internal void Upc()
    {
        Query = OrderBy(t => t.UPC);
    }

    /// <summary>
    /// Orders the query by Quantity.
    /// </summary>
    internal void Qty()
    {
        Query = OrderBy(t => t.Quantity);
    }

    /// <summary>
    /// Orders the query by Category.
    /// </summary>
    internal void Category()
    {
        Query = OrderBy(t => t.Category.BrandName);
    }

    /// <summary>
    /// Orders the query by Quantity.
    /// </summary>
    internal void Quantity()
    {
        Query = OrderBy(t => t.Quantity);
    }

    /// <summary>
    /// Orders the query by Condition Name.
    /// </summary>
    internal void ConditionName()
    {
        Query = OrderBy(t => t.Condition.BrandName);
    }

    /// <summary>
    /// Orders the query by User.
    /// </summary>
    internal void User()
    {
        Query = OrderBy(t => t.User.Name);
    }

    /// <summary>
    /// Orders the query by IsActive status.
    /// </summary>
    internal void IsActive()
    {
        Query = OrderBy(t => t.IsActive);
    }

    /// <summary>
    /// Orders the query by CreatedAt date.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
