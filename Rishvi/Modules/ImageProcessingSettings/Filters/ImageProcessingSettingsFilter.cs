using Rishvi.Modules.ImageProcessingSettings.Models.DTOs;

namespace Rishvi.Modules.ImageProcessingSettings.Filters;

public class ImageProcessingSettingsFilter(
    IQueryable<ListImageProcessingSettingsResponse> query,
    FilterImageProcessingSettingsRequest dto)
    : BaseFilter<ListImageProcessingSettingsResponse, FilterImageProcessingSettingsRequest>(query, dto)
{
    /// <summary>
    /// Filters the query based on the <see cref="ListImageProcessingSettingsResponse.CreatedById"/> property.
    /// </summary>
    internal void CreatedById()
    {
        Query = Query.Where(w => w.CreatedById == Dto.CreatedById);
    }
}
