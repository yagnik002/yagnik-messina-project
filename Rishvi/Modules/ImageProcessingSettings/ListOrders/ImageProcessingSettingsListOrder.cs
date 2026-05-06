using Rishvi.Modules.ImageProcessingSettings.Models.DTOs;

namespace Rishvi.Modules.ImageProcessingSettings.ListOrders;

public class ImageProcessingSettingsListOrder(
    IQueryable<ListImageProcessingSettingsResponse> query, 
    BaseFilterDto dto)
    : BaseListOrder<ListImageProcessingSettingsResponse>(query, dto)
{
    /// <summary>
    /// Orders the query by the user who added the image processing setting.
    /// </summary>
    internal void AddedBy()
    {
        Query = OrderBy(t => t.CreatedBy);
    }

    /// <summary>
    /// Orders the query by the creation date of the image processing setting.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
