using Rishvi.Modules.Core.Helpers;
using Rishvi.Modules.Dashboard.Models.DTOs;

using System.Data.SqlClient;
using System.Globalization;

namespace Rishvi.Modules.Dashboard.Services;


/// <summary>
/// Service for handling dashboard.
/// </summary>
public class DashboardService : IDashboardService
{
    private readonly ConnectionStringSettings _connectionStringSettings;
    public DashboardService(
        IOptions<ConnectionStringSettings> connectionStringSettings)
    {
        _connectionStringSettings = connectionStringSettings.Value;
    }

    /// <summary>
    /// Get Dashboard Detail
    /// </summary>
    /// <param name="obj"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> Get_DashboardDetail(DashboardCountDto obj, IHeaderDictionary header)
    {
        DateTime fromDate = DateTime.ParseExact(obj.fromDate, "yyyy-M-d", CultureInfo.InvariantCulture).Date;
        DateTime toDate = DateTime.ParseExact(obj.toDate, "yyyy-M-d", CultureInfo.InvariantCulture).Date;

        DataSet ds = new DataSet();
        using (SqlConnection conn = new SqlConnection(_connectionStringSettings.Connection))
        {
            SqlCommand cmd1 = new SqlCommand("SP_GetDashboardDetail", conn);

            cmd1.CommandType = CommandType.StoredProcedure;
            cmd1.Parameters.AddWithValue("@UserId", !string.IsNullOrEmpty(obj.userIds) ? obj.userIds : DBNull.Value);
            cmd1.Parameters.AddWithValue("@FromDate", fromDate);
            cmd1.Parameters.AddWithValue("@ToDate", toDate);

            conn.Open();
            SqlDataAdapter da = new SqlDataAdapter();
            da.SelectCommand = cmd1;
            da.Fill(ds);

            conn.Close();
        }

        List<dynamic> dynamicDt = ds.Tables[0].ToDynamic();

        var result = await new Result()
            .SetDataAsync(dynamicDt);

        return await Task.FromResult(result);
    }

    /// <summary>
    /// Get Dashboard Chart Detail
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> Get_DashboardChartDetail(DashboardDetailChartDto dto, IHeaderDictionary header)
    {
        try
        {
            DateTime? fromDate = DateTime.ParseExact(dto.StartDate, "yyyy-M-d", CultureInfo.InvariantCulture).Date;
            DateTime? toDate = DateTime.ParseExact(dto.EndDate, "yyyy-M-d", CultureInfo.InvariantCulture).Date;

            

            DataSet ds = new DataSet();
            using (SqlConnection conn = new SqlConnection(_connectionStringSettings.Connection))
            {
                SqlCommand cmd1 = new SqlCommand("getSubmissionDetails", conn);

                cmd1.CommandType = CommandType.StoredProcedure;
                cmd1.Parameters.AddWithValue("@SubmissionUserIds", !string.IsNullOrEmpty(dto.UserIds) ? dto.UserIds : DBNull.Value);
                
                cmd1.Parameters.AddWithValue("@SubmissionStartDate", fromDate.Value);

                
                cmd1.Parameters.AddWithValue("@SubmissionEndDate", toDate.Value);

                switch (dto.FilterType)
                {
                    case CustomFilterType.StudioForm:
                        cmd1.Parameters.AddWithValue("@DashboardFilterType", (int)CustomFilterType.StudioForm);
                        break;
                    case CustomFilterType.AvgStudioForm:
                        cmd1.Parameters.AddWithValue("@DashboardFilterType", (int)CustomFilterType.AvgStudioForm);
                        break;
                    case CustomFilterType.DatabaseForm:
                        cmd1.Parameters.AddWithValue("@DashboardFilterType", (int)CustomFilterType.DatabaseForm);
                        break;
                    case CustomFilterType.AvgDatabaseForm:
                        cmd1.Parameters.AddWithValue("@DashboardFilterType", (int)CustomFilterType.AvgDatabaseForm);
                        break;
                    case CustomFilterType.ReviewDatabaseForm:
                        cmd1.Parameters.AddWithValue("@DashboardFilterType", (int)CustomFilterType.ReviewDatabaseForm);
                        break;
                    case CustomFilterType.AvgReviewDatabaseForm:
                        cmd1.Parameters.AddWithValue("@DashboardFilterType", (int)CustomFilterType.AvgReviewDatabaseForm);
                        break;
                    default:
                        break;
                }

                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd1;
                da.Fill(ds);
                conn.Close();
            }

            List<dynamic> dynamicDt = ds.Tables[0].ToDynamic();

            var result = await new Result()
                .SetDataAsync(dynamicDt);

            return await Task.FromResult(result);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }

    /// <summary>
    /// Get Reviewer Accuracy
    /// </summary>
    /// <param name="dto"></param>
    /// <param name="header"></param>
    /// <returns></returns>
    public async Task<Result> GetReviewerAccuracy(DashboardDetailChartDto dto, IHeaderDictionary header)
    {
        try
        {
            DateTime? fromDate = DateTime.ParseExact(dto.StartDate, "yyyy-M-d", CultureInfo.InvariantCulture).Date;
            DateTime? toDate = DateTime.ParseExact(dto.EndDate, "yyyy-M-d", CultureInfo.InvariantCulture).Date;

            

            DataSet ds = new DataSet();

            using (SqlConnection conn = new SqlConnection(_connectionStringSettings.Connection))
            {
                SqlCommand cmd1 = new SqlCommand("GetReviewerAccuracy", conn);

                cmd1.CommandType = CommandType.StoredProcedure;
                cmd1.Parameters.AddWithValue("@UserIds", !string.IsNullOrEmpty(dto.UserIds) ? dto.UserIds : DBNull.Value);
                
                
                cmd1.Parameters.AddWithValue("@StartDate", fromDate.Value);

               
                cmd1.Parameters.AddWithValue("@EndDate", toDate.Value);

                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd1;
                da.Fill(ds);
                conn.Close();

            }
            List<dynamic> dynamicDt = ds.Tables[0].ToDynamic();

            var result = await new Result()
                .SetDataAsync(dynamicDt);

            return await Task.FromResult(result);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }
}
