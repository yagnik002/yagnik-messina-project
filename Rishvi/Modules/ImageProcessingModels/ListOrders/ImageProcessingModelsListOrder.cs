using Rishvi.Modules.ImageProcessingModels.Models.DTOs;

namespace Rishvi.Modules.ImageProcessingModels.ListOrders;

public class ImageProcessingModelsListOrder(
    IQueryable<ListImageProcessingModelResponse> query, 
    BaseFilterDto dto)
    : BaseListOrder<ListImageProcessingModelResponse>(query, dto)
{
    /// <summary>
    /// Orders the query by the user who added the image processing model.
    /// </summary>
    internal void AddedBy()
    {
        Query = OrderBy(t => t.CreatedBy);
    }

    /// <summary>
    /// Orders the query by the creation date of the image processing model.
    /// </summary>
    internal void CreatedAt()
    {
        Query = OrderBy(t => t.CreatedAt);
    }
}
