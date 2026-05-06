using Rishvi.Modules.StudioForms.Models;
using Rishvi.Modules.StudioForms.Models.DTOs;

namespace Rishvi.Modules.StudioForms.Filters;

/// <summary>
/// Represents a filter for querying <see cref="StudioForm"/> entities based on the specified criteria.
/// </summary>
public class StudioFormFilter : BaseFilter<StudioForm, StudioFormFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="StudioFormFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="StudioForm"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public StudioFormFilter(IQueryable<StudioForm> query, StudioFormFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Filters the query based on the <see cref="StudioForm.StudioId"/> property.
    /// </summary>
    internal void StudioId()
    {
        Query = Query.Where(w => w.StudioId == Dto.StudioId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="StudioForm.SKU"/> property.
    /// </summary>
    internal void SKU()
    {
        Query = Query.Where(w => w.SKU.ToLower().Contains(Dto.SKU.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="StudioForm.Quantity"/> property.
    /// </summary>
    internal void Quantity()
    {
        Query = Query.Where(w => w.Quantity == Dto.Quantity);
    }

    /// <summary>
    /// Filters the query based on the <see cref="StudioForm.CreatedAt"/> property.
    /// </summary>
    internal void Date()
    {
        Query = Query.Where(w => w.CreatedAt.Date == Dto.Date.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="StudioForm.UserId"/> property.
    /// </summary>
    internal void UserId()
    {
        Query = Query.Where(w => w.UserId == Dto.UserId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="StudioForm.ConditionId"/> property.
    /// </summary>
    internal void ConditionId()
    {
        Query = Query.Where(w => w.ConditionId == Dto.ConditionId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="StudioForm.GenderId"/> property.
    /// </summary>
    internal void GenderId()
    {
        Query = Query.Where(w => w.GenderId == Dto.GenderId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="StudioForm.CategoryId"/> property.
    /// </summary>
    internal void CategoryId()
    {
        Query = Query.Where(w => w.CategoryId == Dto.CategoryId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="StudioForm.CreatedAt"/> property to include records created from the specified date.
    /// </summary>
    internal void FromCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date >= Dto.FromCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="StudioForm.CreatedAt"/> property to include records created up to the specified date.
    /// </summary>
    internal void ToCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date <= Dto.ToCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="StudioForm.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }
}
