using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.ExpressionBuilder.CacheManagers;
using Rishvi.Modules.ExpressionBuilder.Filters;
using Rishvi.Modules.ExpressionBuilder.ListOrders;
using Rishvi.Modules.ExpressionBuilder.Models;
using Rishvi.Modules.ExpressionBuilder.Models.DTOs;
using Rishvi.Modules.ExpressionBuilder.Validators;
using System.Data.Common;
using System.Data.SqlClient;
using Rishvi.Modules.AdminUsers.Services;

namespace Rishvi.Modules.ExpressionBuilder.Services;

/// <summary>
/// Service for managing expression for applicable field
/// </summary>
public class ExpressionForApplicableFieldAdminService : IExpressionForApplicableFieldAdminService
{
    private readonly IRepository<ExpressionForApplicableField> _expressionForApplicableFieldRepository;
    private readonly IRepository<ExpressionBuilderTran> _expressionBuilderTranRepository;
    private readonly IUnitOfWork _unitOfWork;
    private readonly IMapper _mapper;
    private readonly ExpressionForApplicableFieldCreateValidator _expressionForApplicableFieldCreateValidator;
    private readonly ExpressionForApplicableFieldEditValidator _expressionForApplicableFieldEditValidator;
    private readonly ExpressionForApplicableFieldDeleteValidator _expressionForApplicableFieldDeleteValidator;
    private readonly IAdminUserService _adminUserService;
    private readonly ConnectionStringSettings _connectionStringSettings;
    private SqlContext _context { get; }

    public ExpressionForApplicableFieldAdminService(
        IRepository<ExpressionForApplicableField> expressionForApplicableFieldRepository,
        IRepository<ExpressionBuilderTran> expressionBuilderTranRepository,
        IUnitOfWork unitOfWork,
        IMapper mapper,
        ExpressionForApplicableFieldCreateValidator expressionForApplicableFieldCreateValidator,
        ExpressionForApplicableFieldEditValidator expressionForApplicableFieldEditValidator,
        ExpressionForApplicableFieldDeleteValidator expressionForApplicableFieldDeleteValidator,
        IAdminUserService adminUserService,
        SqlContext context,
        IOptions<ConnectionStringSettings> connectionStringSettings)
    {
        _expressionForApplicableFieldRepository = expressionForApplicableFieldRepository;
        _expressionBuilderTranRepository = expressionBuilderTranRepository;
        _unitOfWork = unitOfWork;
        _mapper = mapper;
        _expressionForApplicableFieldCreateValidator = expressionForApplicableFieldCreateValidator;
        _expressionForApplicableFieldEditValidator = expressionForApplicableFieldEditValidator;
        _expressionForApplicableFieldDeleteValidator = expressionForApplicableFieldDeleteValidator;
        _adminUserService = adminUserService;
        _context = context;
        _connectionStringSettings = connectionStringSettings.Value;
    }

    /// <summary>
    /// List all expression for applicable field
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> ListAsync(ExpressionForApplicableFieldFilterDto dto, IHeaderDictionary header)
    {
        var filter = dto ?? new ExpressionForApplicableFieldFilterDto();

        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
        bool isAdministrator = await _adminUserService.Check_LoggedInUserIsAdministratorOrNotAsync(loggedInUserId);

        var query = _expressionForApplicableFieldRepository
            .AsNoTracking()
            .Where(w => isAdministrator || w.CreatedById == loggedInUserId)
            .Select(t => new ExpressionForApplicableFieldListDto
            {
                Id = t.Id,
                Name = t.Name,
                BaseTable = t.BaseTable,
                CreatedById = t.CreatedById,
                CreatedBy = t.CreatedBy.Name,
                CreatedAt = t.CreatedAt,
                IdColumnName = t.IdColumnName,
                LookupMasterName = t.LookUpMaster.Name,
                NameColumnName = t.NameColumnName,
            });

        query = new ExpressionForApplicableFieldFilter(query, filter)
            .FilteredQuery();
        query = new ExpressionForApplicableFieldListOrder(query, filter)
            .OrderByQuery();

        var result = await new Result()
            .SetPagingAsync(filter, query.Count());

        result.Data = query
            .ToPaged(result.Paging.Page, result.Paging.Size)
            .ToList();

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Create expression for applicable field
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> CreateAsync(ExpressionForApplicableFieldCreateDto dto, IHeaderDictionary header)
    {
        var result = await _expressionForApplicableFieldCreateValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
            return result;

        var entity = _mapper.Map<ExpressionForApplicableField>(dto);
        entity.IsActive = true;
        entity.CreatedById = DeserializeToken.GetLoggedInUserId(header);

        await _expressionForApplicableFieldRepository.AddAsync(entity);
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);

        ClearCache();

        return result;
    }

    /// <summary>
    /// Edit expression for applicable field
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> EditAsync(ExpressionForApplicableFieldEditDto dto)
    {
        dto ??= new ExpressionForApplicableFieldEditDto();

        var result = await _expressionForApplicableFieldEditValidator
            .ValidateResultAsync(dto);

        if (!result.Success)
        {
            return result;
        }

        var entity = await _expressionForApplicableFieldRepository
            .AsNoTracking()
            .FirstAsync(s => s.Id == dto.Id);

        _mapper.Map(dto, entity);
        entity.IsActive = true;

        await _expressionForApplicableFieldRepository.UpdateAsync(entity);
        await _unitOfWork.CommitAsync();

        await result.SetIdAsync(entity.Id);
        await result.SetSuccessAsync(Messages.RecordSaved);

        return result;
    }

    /// <summary>
    /// Delete expression for applicable field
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

            var result = await _expressionForApplicableFieldDeleteValidator
                .ValidateResultAsync(dto?.Ids);

            if (!result.Success)
                return result;

            var alreadyUsedExpressionForApplicableFieldIds = new List<Guid>();

            var alreadyUsedExpressionForApplicableFieldIds1 = _expressionBuilderTranRepository
                .AsNoTracking()
                .Where(a => dto.Ids.Contains(a.ExpressionForApplicableFieldId))
                .Select(s => s.ExpressionForApplicableFieldId)
                .ToList();

            alreadyUsedExpressionForApplicableFieldIds.AddRange(alreadyUsedExpressionForApplicableFieldIds1);

            if (alreadyUsedExpressionForApplicableFieldIds.Count != 0)
            {
                return await new Result()
                    .SetData(false)
                    .SetSuccessAsync("Total 0 record(s) has been deleted and it is used with other record(s) because we have found " + alreadyUsedExpressionForApplicableFieldIds.Count + " record(s) use this expression for applicable field to other screen.");
            }
            else
            {
                foreach (var id in dto.Ids)
                {
                    await _expressionForApplicableFieldRepository.DeleteAsync(id);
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

            if (ex.Message.Contains("The DELETE statement conflicted with the REFERENCE constraint \"FK_ExpressionBuilderTran_ExpressionForApplicableField_ExpressionForApplicableFieldId\". "))
                return await new Result()
                    .SetErrorAsync("Can not delete this expression for applicable field. this expression for applicable field is already in used.");
            else
                return await new Result()
                    .SetErrorAsync(ex.Message);
        }
    }

    /// <summary>
    /// Get expression for applicable field by id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> EditDeleteAsync(Guid id, Guid deleteId)
    {

        if (deleteId == id)
            return await new Result()
                .SetData(false)
                .SetErrorAsync("Record should be different");

        var entity = await _expressionForApplicableFieldRepository
            .AsNoTracking()
            .Where(s => s.Id == deleteId).ToListAsync();

        if (entity == null)
        {
            return new Result() { Success = false };
        }

        DbCommand cmd = _context
            .LoadStoredProc("sp_EditDeleteExpressionBuilderTran")
            .WithSqlParam("@id", id)
            .WithSqlParam("@deleteId", deleteId);


        DbHelper.ExecuteStoredProc<dynamic>(cmd);

        return await new Result()
            .SetData(true)
            .SetSuccessAsync("Record assigned successfully.");
    }

    /// <summary>
    /// Get expression for applicable field by id
    /// </summary>
    /// <param name="id"></param>
    /// <returns></returns>
    public async Task<Result> ByIdAsync(Guid id)
    {
        var expressionForApplicableFieldEditDto = new ExpressionForApplicableFieldEditDto();

        if (id == Guid.Empty)
        {
            return await new Result()
                .SetDataAsync(expressionForApplicableFieldEditDto);
        }

        var entity = await _expressionForApplicableFieldRepository
            .AsNoTracking()
            .FirstOrDefaultAsync(s => s.Id == id);

        expressionForApplicableFieldEditDto = _mapper.Map<ExpressionForApplicableFieldEditDto>(entity);

        return await new Result()
            .SetDataAsync(expressionForApplicableFieldEditDto);
    }

    /// <summary>
    /// Clear cache
    /// </summary>
    private static void ClearCache()
    {
        ExpressionForApplicableFieldCacheManager.ClearCache();
    }

    /// <summary>
    /// Import expression for applicable field
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public async Task<Result> ImportExpressionForApplicableFieldAsync(List<ExpressionForApplicableFieldImportCreateDto> dto)
    {
        for (int i = 0; i < dto.Count;)
        {
            var expressionForApplicableFieldList = dto.Skip(i).Take(2000).ToList();

            DbCommand cmd = _context
                .LoadStoredProc("sp_InsertExpressionForApplicableField")
                .WithSqlParam("json", JsonConvert.SerializeObject(expressionForApplicableFieldList));

            var insertresult = await DbHelper
                .ExecuteStoredProcWithReturnList<SPResponseDto>(cmd);

            if (insertresult != null && insertresult.Count > 0)
            {
                return await new Result()
                    .SetErrorAsync(insertresult[0].ErrorMessage);
            }

            i += 2000;
        }

        return await new Result()
            .SetSuccessAsync("Data has been imported successfully.");
    }

    /// <summary>
    /// Get expression for applicable field for dropdown
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetExpressionForApplicableFieldForDropdown()
    {
        var results = _expressionForApplicableFieldRepository
            .AsNoTracking()
            .OrderBy(o => o.Name)
            .Select(s => new IdNameDto()
            {
                Id = s.Id,
                Name = s.Name
            }).ToList();

        return await new Result()
            .SetDataAsync(results);
    }

    /// <summary>
    /// Get all table names
    /// </summary>
    /// <returns></returns>
    public async Task<Result> GetAllTableNames()
    {
        DataSet ds = new DataSet();

        using (SqlConnection conn = new SqlConnection(_connectionStringSettings.Connection))
        {
            SqlCommand cmd1 = new SqlCommand("sp_GetAllTablesName", conn);
            cmd1.CommandType = CommandType.StoredProcedure;

            conn.Open();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd1;
            da.Fill(ds);
            conn.Close();
        }

        List<dynamic> dynamicDt = ds.Tables[0].ToDynamic();

        return await new Result()
            .SetDataAsync(dynamicDt);
    }

    /// <summary>
    /// Get all column names by table
    /// </summary>
    /// <param name="tableName"></param>
    /// <returns></returns>
    public async Task<Result> GetAllColumnNamesByTable(string tableName)
    {
        DataSet ds = new DataSet();

        using (SqlConnection conn = new SqlConnection(_connectionStringSettings.Connection))
        {
            SqlCommand cmd1 = new SqlCommand("sp_GetAllColumnNameByTableName", conn);
            cmd1.CommandType = CommandType.StoredProcedure;

            cmd1.Parameters.AddWithValue("@TableName", tableName);
            conn.Open();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd1;
            da.Fill(ds);
            conn.Close();
        }

        List<dynamic> dynamicDt = ds.Tables[0].ToDynamic();

        return await new Result()
            .SetDataAsync(dynamicDt);
    }
}
