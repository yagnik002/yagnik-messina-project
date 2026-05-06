using Rishvi.Modules.AdminUsers.Services;
using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.ExpressionBuilder.CacheManagers;
using Rishvi.Modules.ExpressionBuilder.Filters;
using Rishvi.Modules.ExpressionBuilder.ListOrders;
using Rishvi.Modules.ExpressionBuilder.Models;
using Rishvi.Modules.ExpressionBuilder.Models.DTOs;

using System.Data.SqlClient;

namespace Rishvi.Modules.ExpressionBuilder.Services;

/// <summary>
/// Service for managing expression builder
/// </summary>
public class ExpressionBuilderService : IExpressionBuilderAdminService
{
    private readonly IRepository<Models.ExpressionBuilder> _expressionBuilderRepository;
    private readonly IRepository<ExpressionBuilderTran> _expressionBuilderTranRepository;
    private readonly IUnitOfWork _unitOfWork;
    
    private readonly IAdminUserService _adminUserService;
    private readonly ConnectionStringSettings _connectionStringSettings;

    public ExpressionBuilderService(
        IRepository<Models.ExpressionBuilder> expressionBuilderRepository,
        IRepository<ExpressionBuilderTran> expressionBuilderTranRepository,
        IUnitOfWork unitOfWork, IMapper mapper,
        IAdminUserService adminUserService,
        IOptions<ConnectionStringSettings> connectionStringSettings)
    {
        _expressionBuilderRepository = expressionBuilderRepository;
        _expressionBuilderTranRepository = expressionBuilderTranRepository;
        
        _unitOfWork = unitOfWork;
        _adminUserService = adminUserService;
        _connectionStringSettings = connectionStringSettings.Value;
    }

    /// <summary>
    /// List all expression builder
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(ExpressionBuilderFilterDto dto, IHeaderDictionary header)
    {
        var filter = dto ?? new ExpressionBuilderFilterDto();

        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
        bool isAdministrator = await _adminUserService.Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);

        var query = _expressionBuilderRepository
            .AsNoTracking()
            .Where(w => isAdministrator || w.CreatedById == loggedInUserId)
            .Select(t => new ExpressionBuilderListDto
            {
                Id = t.Id,
                ExpressionForId = t.ExpressionForId,
                ExpressionForName = t.ExpressionFor.Name,
                ExpressionValue = t.ExpressionValue,
                ExpressionResult = t.ExpressionResult,
                CreatedById = t.CreatedById,
                CreatedBy = t.CreatedBy.Name,
                CreatedAt = t.CreatedAt,
            });

        query = new ExpressionBuilderFilter(query, filter)
            .FilteredQuery();
        query = new ExpressionBuilderListOrder(query, filter)
            .OrderByQuery();

        var result = await new Result()
            .SetPagingAsync(filter, query.Count());

        result.Data = query
            .ToPaged(result.Paging.Page, result.Paging.Size).ToList();

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Create expression builder
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(ExpressionBuilderCustomDto dto, IHeaderDictionary header)
    {
        Guid CreatedById = DeserializeToken.GetLoggedInUserId(header);

        try
        {
            List<Models.ExpressionBuilder> list = new List<Models.ExpressionBuilder>();
            List<Models.ExpressionBuilderTran> Tranlist = new List<Models.ExpressionBuilderTran>();

            foreach (var item in dto.Data)
            {
                Models.ExpressionBuilder newexpressionbuilder = new Models.ExpressionBuilder()
                {
                    Id = Guid.NewGuid(),
                    ExpressionForId = dto.ExpressionForId,
                    ExpressionValue = GetExpressionValuesConcatenated(item),
                    ExpressionResult = (string)item.SizeValueToShow,
                    CreatedById = CreatedById,
                };

                list.Add(newexpressionbuilder);
                var expressions = dto.ExpressionForApplicableFields
                .Select(field =>
                {
                    var fieldName = field.Name;
                    if (item.ContainsKey(fieldName + "_text"))
                    {
                        return new Models.ExpressionBuilderTran
                        {
                            Id = Guid.NewGuid(),
                            ExpressionBuilderId = newexpressionbuilder.Id,
                            CreatedById = CreatedById,
                            ExpressionForApplicableFieldId = field.Id,
                            ExpressionForApplicableFieldValue = (string)item[fieldName + "_text"],
                            OptionValue = (string)item[fieldName + "_option"]
                        };
                    }
                    return null;
                })
                .Where(expression => expression != null)
                .ToList();

                Tranlist.AddRange(expressions);
            }

            if (list.Count > 0)
            {
                await _expressionBuilderRepository.AddListAsync(list);
                await _expressionBuilderTranRepository.AddListAsync(Tranlist);
            }

            await _unitOfWork.CommitAsync();

            ClearCache();

            return await new Result()
                .SetSuccessAsync(Messages.RecordSaved);
        }
        catch (Exception ex)
        {
            return await new Result()
                .SetErrorAsync(ex.Message);
        }
    }

    /// <summary>
    /// Get concatenated values of expression
    /// </summary>
    /// <param name="item"></param>
    /// <returns></returns>
    private static string GetExpressionValuesConcatenated(JObject item)
    {
        string[] propertiesToRemove = new string[] { "SizeValueToShow", "select" };


        var matchingColumns = item.Properties()
            .Where(p => !propertiesToRemove.Contains(p.Name) && p.Name.Contains("_text", StringComparison.OrdinalIgnoreCase))
            .ToList();

        string result = string.Join(" | ", matchingColumns.Select(column => column.Value.ToString()));

        return result;
    }

    /// <summary>
    /// Delete expression builder
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> DeleteAsync(IdsDto dto)
    {
        try
        {
            if (dto == null || dto.Ids.Count == 0)
            {
                return await new Result()
                    .SetErrorAsync(Messages.SelectAtLeastOneItemFromList);
            }

            var alreadyUsedExpressionBuilderIds = new List<Guid>();

            var alreadyUsedExpressionBuilderIds1 = _expressionBuilderTranRepository
                .AsNoTracking()
                .Where(a => dto.Ids.Contains(a.ExpressionBuilderId)).Select(s => s.ExpressionBuilderId)
                .ToList();

            alreadyUsedExpressionBuilderIds.AddRange(alreadyUsedExpressionBuilderIds1);

            if (alreadyUsedExpressionBuilderIds.Count != 0)
            {
                return await new Result()
                    .SetData(false)
                    .SetSuccessAsync("Total 0 record(s) has been deleted and it is used with other record(s) because we have found " + alreadyUsedExpressionBuilderIds.Count + " record(s) use this expression builder to other screen.");
            }
            else
            {
                foreach (var id in dto.Ids)
                {
                    await _expressionBuilderRepository.DeleteAsync(id);
                }

                await _unitOfWork.CommitAsync();

                ClearCache();

                return await new Result()
                    .SetData(true)
                    .SetSuccessAsync("Total " + dto.Ids.Count + " record(s) has been deleted.");
            }
        }
        catch (Exception ex)
        {

            if (ex.Message.Contains("The DELETE statement conflicted with the REFERENCE constraint \"FK_ExpressionBuilderTran_ExpressionBuilder_ExpressionBuilderId\". "))
                return await new Result()
                    .SetErrorAsync("Can not delete this expression builder. this expression builder is already in used.");
            else
                return await new Result()
                    .SetErrorAsync(ex.Message);
        }
    }

    /// <summary>
    /// Export data for database form
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="studioId"></param>
    /// <param name="date"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ExportDataForDatabaseForm(Guid userId, Guid studioId, string date, IHeaderDictionary header)
    {
        DataSet ds = GetExpressionDataForDatabaseFromExport(userId, studioId, date);
        List<dynamic> dynamicDt = ds.Tables[0].ToDynamic();

        var result = await new Result()
            .SetDataAsync(dynamicDt);

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Get expression data for database from export
    /// </summary>
    /// <param name="userId"></param>
    /// <param name="studioId"></param>
    /// <param name="date"></param>
    /// <returns></returns>
    private DataSet GetExpressionDataForDatabaseFromExport(Guid userId, Guid studioId, string date)
    {
        DataSet ds = new DataSet();
        try
        {
            using (SqlConnection conn = new SqlConnection(_connectionStringSettings.Connection))
            {
                SqlCommand cmd1 = new SqlCommand("sp_GetExpressionDataForDatabaseFromExport", conn);
                cmd1.CommandType = CommandType.StoredProcedure;

                cmd1.Parameters.AddWithValue("@UserId", userId);
                cmd1.Parameters.AddWithValue("@StudioId", studioId);
                cmd1.Parameters.AddWithValue("@Date", date);

                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd1;
                da.Fill(ds);

                conn.Close();

            }
        }
        catch (SqlException sqlEx)
        {
            throw new InvalidOperationException("An error occurred", sqlEx);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException("An error occurred", ex);
        }
        return ds;
    }

    /// <summary>
    /// Clear cache
    /// </summary>
    private static void ClearCache()
    {
        ExpressionBuilderCacheManager.ClearCache();
    }
}
