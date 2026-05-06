using Rishvi.Modules.BrandTagsManagement.Models.DTOs;

namespace Rishvi.Modules.BrandTagsManagement.ListOrders;

/// <summary>
/// Represents a list order for BrandTags entities.
/// </summary>
/// <remarks>
/// This class inherits from <see cref="BaseListOrder{T}"/> and provides functionality to order BrandTags entities.
/// </remarks>
public class BrandTagsManagementListOrder : BaseListOrder<BrandTagsListDto>
{
    /// <summary>
    /// Initializes a new instance of the <see cref="BrandTagsManagementListOrder"/> class.
    /// </summary>
    /// <param name="query">The queryable collection of BrandTagsListDto entities.</param>
    /// <param name="dto">The filter data transfer object.</param>
    public BrandTagsManagementListOrder(IQueryable<BrandTagsListDto> query, BaseFilterDto dto) : base(query, dto)
    {
    }

    /// <summary>
    /// Orders the query by the BrandName property of BrandTagsListDto.
    /// </summary>
    internal void TagsName()
    {
        Query = OrderBy(t => t.BrandName);
    }

    /// <summary>
    /// Orders the query by the CreatedBy property of BrandTagsListDto.
    /// </summary>
    internal void AddedBy()
    {
        Query = OrderBy(t => t.CreatedBy);
    }

    /// <summary>
    /// Orders the query by the CreatedAt property of BrandTagsListDto.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
