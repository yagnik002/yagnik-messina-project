using Rishvi.Modules.ErrorLogs.Models;

using System.Data.SqlClient;

namespace Rishvi.Modules.ErrorLogs.Services;

/// <summary>
/// Service for managing error logs
/// </summary>
public class ErrorLogService : IErrorLogService
{
    private readonly IUnitOfWork _unitOfWork;
    private readonly IRepository<ErrorLog> _errorLogRepository;
    private readonly ConnectionStringSettings _connectionStringSettings;

    public ErrorLogService(IUnitOfWork unitOfWork,
        IRepository<ErrorLog> errorLogRepository,
        IOptions<ConnectionStringSettings> connectionStringSettings)
    {
        _unitOfWork = unitOfWork;
        _errorLogRepository = errorLogRepository;
        _connectionStringSettings = connectionStringSettings.Value;
    }

    /// <summary>
    /// Create error log using stored procedure
    /// </summary>
    /// <param name="dto"></param>
    public void CreateBySP(ErrorLog dto)
    {
        try
        {
            using (SqlConnection conn = new SqlConnection(_connectionStringSettings.Connection))
            {
                string query = @"Insert Into ErrorLog (ErrorLogID,Name,Description,CreatedAt,UpdatedAt) 
                    Values (@ErrorLogId,@Name,@Description,@CreatedAt,@UpdatedAt)";

                SqlCommand cmd1 = new SqlCommand(query, conn);
                cmd1.CommandType = CommandType.Text;

                cmd1.Parameters.AddWithValue("@ErrorLogId", Guid.NewGuid());
                cmd1.Parameters.AddWithValue("@Name", dto.Name);
                cmd1.Parameters.AddWithValue("@Description", dto.Description);
                cmd1.Parameters.AddWithValue("@CreatedAt", DateTime.Now);
                cmd1.Parameters.AddWithValue("@UpdatedAt", DateTime.Now);

                conn.Open();
                cmd1.ExecuteNonQuery();
                conn.Close();
            }
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }

    /// <summary>
    /// Create error log
    /// </summary>
    /// <param name="dto"></param>
    /// <returns></returns>
    public bool Create(ErrorLog dto)
    {
        try
        {
            dto.ErrorLogID = Guid.NewGuid();
            dto.CreatedAt = DateTime.Now;
            dto.UpdatedAt = DateTime.Now;

            _errorLogRepository.Add(dto);
            _unitOfWork.Commit();

            return true;
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }
}
