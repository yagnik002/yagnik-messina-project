using Rishvi.Modules.Tasks.Models.DTOs;

using Version = Rishvi.Modules.Tasks.Models.Version;

namespace Rishvi.Modules.Tasks.Filters;

/// <summary>
/// Represents a filter for querying <see cref="Version"/> entities based on the specified criteria.
/// </summary>
public class VersionFilter : BaseFilter<Version, VersionFilterDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="VersionFilter"/> class.
    /// </summary>
    /// <param name="query">The initial queryable collection of <see cref="Version"/> entities.</param>
    /// <param name="dto">The data transfer object containing the filter criteria.</param>
    public VersionFilter(IQueryable<Version> query, VersionFilterDto dto) : base(query, dto) { }

    /// <summary>
    /// Filters the query based on the <see cref="Version.VersionNumber"/> property.
    /// </summary>
    internal void VersionNumber()
    {
        Query = Query.Where(w => w.VersionNumber.ToLower().Contains(Dto.VersionNumber.ToLower()));
    }

    /// <summary>
    /// Filters the query based on the <see cref="Version.CreatedAt"/> property to include entities created from the specified date.
    /// </summary>
    internal void FromCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date >= Dto.FromCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="Version.CreatedAt"/> property to include entities created up to the specified date.
    /// </summary>
    internal void ToCreatedAt()
    {
        Query = Query.Where(w => w.CreatedAt.Date <= Dto.ToCreatedAt.Value.Date);
    }

    /// <summary>
    /// Filters the query based on the <see cref="Version.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }
}
