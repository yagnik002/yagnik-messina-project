using Rishvi.Modules.Types.Models.DTOs;

namespace Rishvi.Modules.Types.Services;
/// <summary>
/// Service for importing and exporting types.
/// </summary>
public interface ITypeImportExportService
{
   
        Task<Result> ImportTypeAsync(List<TypeImportCreateDto> dto, ImportType typeImport);
}
