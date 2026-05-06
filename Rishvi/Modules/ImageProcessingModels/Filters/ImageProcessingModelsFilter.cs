using Rishvi.Modules.ImageProcessingModels.Models.DTOs;

namespace Rishvi.Modules.ImageProcessingModels.Filters;

public class ImageProcessingModelsFilter(
    IQueryable<ListImageProcessingModelResponse> query,
    FilterImageProcessingModelsRequest dto)
    : BaseFilter<ListImageProcessingModelResponse, FilterImageProcessingModelsRequest>(query, dto)
{
    /// <summary>
    /// Filters the query based on the <see cref="ListImageProcessingModelResponse.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }
    
    /// <summary>
    /// Filters the query based on the <see cref="ListImageProcessingModelResponse.Name"/> property.
    /// </summary>
    internal void Name()
    {
        Query = Query.Where(w => w.Name.ToLower().Contains(dto.Name.ToLower()));
    }
}
