using Version = Rishvi.Modules.Tasks.Models.Version;

namespace Rishvi.Modules.Tasks.ListOrders;

/// <summary>
/// Represents a class that provides ordering functionality for a list of Version entities.
/// Inherits from <see cref="BaseListOrder{Version}"/>.
/// </summary>
public class VersionListOrder : BaseListOrder<Version>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="VersionListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of Version entities.</param>
    /// <param name="dto">The filter data transfer object.</param>
    public VersionListOrder(IQueryable<Version> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by VersionNumber.
    /// </summary>
    internal void VersionNumber()
    {
        Query = OrderBy(t => t.VersionNumber);
    }

    /// <summary>
    /// Orders the query by IsDelete.
    /// </summary>
    internal void IsDelete()
    {
        Query = OrderBy(t => t.IsDelete);
    }

    /// <summary>
    /// Orders the query by IsActive.
    /// </summary>
    internal void IsActive()
    {
        Query = OrderBy(t => t.IsActive);
    }

    /// <summary>
    /// Orders the query by IsProduction.
    /// </summary>
    internal void IsProduction()
    {
        Query = OrderBy(t => t.IsProduction);
    }

    /// <summary>
    /// Orders the query by IsCurrentVersion.
    /// </summary>
    internal void IsCurrentVersion()
    {
        Query = OrderBy(t => t.IsCurrentVersion);
    }

    /// <summary>
    /// Orders the query by IsLatestVersion.
    /// </summary>
    internal void IsLatestVersion()
    {
        Query = OrderBy(t => t.IsLatestVersion);
    }

    /// <summary>
    /// Orders the query by IsStaging.
    /// </summary>
    internal void IsStaging()
    {
        Query = OrderBy(t => t.IsStaging);
    }

    /// <summary>
    /// Orders the query by the name of the user who added the version.
    /// </summary>
    internal void AddedBy()
    {
        Query = OrderBy(t => t.CreatedBy.Name);
    }

    /// <summary>
    /// Orders the query by the creation date.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
