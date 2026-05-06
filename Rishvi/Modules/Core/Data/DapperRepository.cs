using Dapper;

using static Dapper.SqlMapper;

using SqlConnection = Microsoft.Data.SqlClient.SqlConnection;
using SqlTransaction = Microsoft.Data.SqlClient.SqlTransaction;

namespace Rishvi.Modules.Core.Data;

/// <summary>
/// Interface for Dapper Repository
/// </summary>
public interface IDapperRepository
{
    T QueryFirst<T>(string Query, object parameters = null, SqlTransaction transaction = null);

    T QuerySingle<T>(string query, object parameters = null, SqlTransaction transaction = null);

    List<TEntity> GetAll<TEntity>(string Query, object parameters = null, SqlTransaction transaction = null);

    object QueryMultiple<T>(string Query, object parameters = null, SqlTransaction transaction = null);

    void Execute(string Query, object parameters, SqlTransaction transaction = null);
}

/// <summary>
/// Dapper Repository
/// </summary>
public class DapperRepository : IDapperRepository
{
    public static string ConnectionString { get; set; }

    /// <summary>
    /// Query First
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="Query"></param>
    /// <param name="parameters"></param>
    /// <param name="transaction"></param>
    /// <returns></returns>
    public T QueryFirst<T>(string Query, object parameters = null, SqlTransaction transaction = null)
    {
        using SqlConnection connection = new SqlConnection(ConnectionString);
        return connection.QueryFirst<T>(Query, parameters, transaction);
    }

    /// <summary>
    /// Query Single
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="query"></param>
    /// <param name="parameters"></param>
    /// <param name="transaction"></param>
    /// <returns></returns>
    public T QuerySingle<T>(string query, object parameters = null, SqlTransaction transaction = null)
    {
        try
        {
            if (transaction != null)
            {
                return transaction.Connection.QuerySingle<T>(query, parameters, transaction);
            }

            using SqlConnection connection = new SqlConnection(ConnectionString);
            return connection.QuerySingle<T>(query, parameters, transaction);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }

    /// <summary>
    /// Get All
    /// </summary>
    /// <typeparam name="TEntity"></typeparam>
    /// <param name="Query"></param>
    /// <param name="parameters"></param>
    /// <param name="transaction"></param>
    /// <returns></returns>
    public List<TEntity> GetAll<TEntity>(string Query, object parameters = null, SqlTransaction transaction = null)
    {
        using var connection = new SqlConnection(ConnectionString);
        var data = connection.Query<TEntity>(Query, parameters);
        return data.ToList();
    }

    /// <summary>
    /// Query Multiple
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="Query"></param>
    /// <param name="parameters"></param>
    /// <param name="transaction"></param>
    /// <returns></returns>
    public object QueryMultiple<T>(string Query, object parameters = null, SqlTransaction transaction = null)
    {
        using SqlConnection connection = new SqlConnection(ConnectionString);
        using var multi = connection.QueryMultiple(Query, parameters, commandType: System.Data.CommandType.StoredProcedure);
        var data = multi.Read<T>().ToList();
        var total = multi.Read<int>().First();
        return new { data, total };
    }

    /// <summary>
    /// Execute
    /// </summary>
    /// <param name="Query"></param>
    /// <param name="parameters"></param>
    /// <param name="transaction"></param>
    public void Execute(string Query, object parameters, SqlTransaction transaction = null)
    {
        if (transaction == null)
        {
            using SqlConnection connection = new SqlConnection(ConnectionString);
            connection.Execute(Query, parameters, transaction);
        }
        else
        {
            transaction.Connection.Execute(Query, parameters, transaction);
        }
    }
}
