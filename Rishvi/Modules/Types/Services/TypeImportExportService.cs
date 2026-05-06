using Rishvi.Modules.Types.Models.DTOs;

using System.Data.Common;

namespace Rishvi.Modules.Types.Services;

/// <summary>
/// Service for importing and exporting types.
/// </summary>
public class TypeImportExportService : ITypeImportExportService
{
    private SqlContext _context { get; }

    public TypeImportExportService(SqlContext context)
    {
        _context = context;
    }

    /// <summary>
    /// Import types.
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="typeImport"></param>
    /// <returns></returns>
    public async Task<Result> ImportTypeAsync(List<TypeImportCreateDto> dto, ImportType typeImport)
    {
        string StoredProcName = "";

        switch (typeImport)
        {
            case ImportType.FabricFits:
                StoredProcName = "sp_InsertFabricFits";
                break;
            case ImportType.Features:
                StoredProcName = "sp_InsertFeatures";
                break;
            case ImportType.Items:
                StoredProcName = "sp_InsertItems";
                break;
            default:
                break;
        }

        if (!string.IsNullOrEmpty(StoredProcName))
        {
            for (int i = 0; i < dto.Count;)
            {
                var typeList = dto.Skip(i).Take(2000).ToList();

                DbCommand cmd = _context
                    .LoadStoredProc(StoredProcName)
                    .WithSqlParam("json", JsonConvert.SerializeObject(typeList));

                var insertresult = await DbHelper
                    .ExecuteStoredProcWithReturnList<SPResponseDto>(cmd);

                if (insertresult != null && insertresult.Count > 0)
                {
                    return await new Result()
                        .SetErrorAsync(insertresult[0].ErrorMessage);
                }

                i += 2000;
            }
        }

        return await new Result()
            .SetSuccessAsync("Data has been imported successfully.");
    }
}
