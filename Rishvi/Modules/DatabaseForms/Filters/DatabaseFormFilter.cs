using Rishvi.Modules.DatabaseForms.Models;
using Rishvi.Modules.DatabaseForms.Models.DTOs;

namespace Rishvi.Modules.DatabaseForms.Filters;

/// <summary>
/// Represents a filter for querying <see cref="DatabaseForm"/> entities based on the specified criteria.
/// </summary>
public class DatabaseFormFilter : BaseFilter<DatabaseForm, DatabaseFormFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DatabaseFormFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="DatabaseForm"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public DatabaseFormFilter(IQueryable<DatabaseForm> query, DatabaseFormFilterDto dto) : base(query, dto) { }

    /// <summary>
    /// Filters the query based on the <see cref="DatabaseForm.SKU"/> property.
    /// </summary>
    internal void SKU()
    {
        Query = Query.Where(w => w.SKU.ToLower().Contains(Dto.SKU.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="DatabaseForm.DatabaseFormTitle"/> property.
    /// </summary>
    internal void DatabaseFormTitle()
    {
        Query = Query.Where(w => w.DatabaseFormTitle.ToLower().Contains(Dto.DatabaseFormTitle.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="DatabaseForm.StudioForm.StudioId"/> property.
    /// </summary>
    internal void StudioId()
    {
        Query = Query.Where(w => w.StudioForm.StudioId == Dto.StudioId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="DatabaseForm.UserId"/> property.
    /// </summary>
    internal void UserId()
    {
        Query = Query.Where(w => w.UserId == Dto.UserId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="DatabaseForm.CreatedAt"/> property.
    /// </summary>
    internal void Date()
    {
        Query = Query.Where(w => w.CreatedAt.Date == Dto.Date.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="DatabaseForm.ConditionId"/> property.
    /// </summary>
    internal void ConditionId()
    {
        Query = Query.Where(w => w.ConditionId == Dto.ConditionId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="DatabaseForm.GenderId"/> property.
    /// </summary>
    internal void GenderId()
    {
        Query = Query.Where(w => w.GenderId == Dto.GenderId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="DatabaseForm.Quantity"/> property.
    /// </summary>
    internal void Quantity()
    {
        Query = Query.Where(w => w.Quantity == Dto.Quantity);
    }

    /// <summary>
    /// Filters the query based on the <see cref="DatabaseForm.CategoryId"/> property.
    /// </summary>
    internal void CategoryId()
    {
        Query = Query.Where(w => w.CategoryId == Dto.CategoryId);
    }

    /// <summary>
    /// Filters the query based on the <see cref="DatabaseForm.IsImportToLinnworks"/> property.
    /// </summary>
    internal void IsImportToLinnworks()
    {
        Query = Query.Where(w => w.IsImportToLinnworks == Dto.IsImportToLinnworks);
    }

    /// <summary>
    /// Filters the query based on the <see cref="DatabaseForm.CreatedAt"/> property for records created after the specified date and time.
    /// </summary>
    internal void FromCreatedAt()
    {
        var FromCreatedAt = Dto.FromCreatedAt.Value.AddSeconds(-Dto.FromCreatedAt.Value.Second);
        Query = Query.Where(w => w.CreatedAt >= FromCreatedAt);
    }

    /// <summary>
    /// Filters the query based on the <see cref="DatabaseForm.CreatedAt"/> property for records created before the specified date and time.
    /// </summary>
    internal void ToCreatedAt()
    {
        var ToCreatedAt = Dto.ToCreatedAt.Value.AddSeconds(59 - Dto.ToCreatedAt.Value.Second);
        Query = Query.Where(w => w.CreatedAt <= ToCreatedAt);
    }

    /// <summary>
    /// Filters the query based on the <see cref="DatabaseForm.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }

    /// <summary>
    /// Filters the query based on the <see cref="DatabaseForm.Price"/> property.
    /// </summary>
    internal void Price()
    {
        Query = Query.Where(w => w.Price == Dto.Price);
    }
}
