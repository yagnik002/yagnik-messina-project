using System.Data.Common;
using System.Dynamic;
using System.Reflection;

namespace Rishvi.Modules.Core.Data;

/// <summary>
/// Db Helper
/// </summary>
public static class DbHelper
{
    /// <summary>
    /// Load Stored Procedure
    /// </summary>
    /// <param name="context"></param>
    /// <param name="storedProcName"></param>
    /// <returns></returns>
    public static DbCommand LoadStoredProc(this SqlContext context, string storedProcName)
    {
        var cmd = context.Database.GetDbConnection().CreateCommand();
        cmd.CommandText = storedProcName;
        cmd.CommandType = CommandType.StoredProcedure;
        return cmd;
    }

    /// <summary>
    /// With SQL Param
    /// </summary>
    /// <param name="cmd"></param>
    /// <param name="paramName"></param>
    /// <param name="paramValue"></param>
    /// <returns></returns>
    /// <exception cref="InvalidOperationException"></exception>
    public static DbCommand WithSqlParam(this DbCommand cmd, string paramName, object paramValue)
    {
        if (string.IsNullOrEmpty(cmd.CommandText))
            throw new InvalidOperationException("Call LoadStoredProc before using this method");

        var param = cmd.CreateParameter();
        param.ParameterName = paramName;
        param.Value = paramValue ?? DBNull.Value;
        cmd.Parameters.Add(param);
        return cmd;
    }

    /// <summary>
    /// Map To List
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="dr"></param>
    /// <returns></returns>
    private static List<T> MapToList<T>(this DbDataReader dr)
    {
        var objList = new List<T>();
        var props = typeof(T).GetRuntimeProperties();

        var colMapping = dr.GetColumnSchema()
          .Where(x => props.Any(y => y.Name.ToLower() == x.ColumnName.ToLower()))
          .ToDictionary(key => key.ColumnName.ToLower());

        if (dr.HasRows)
        {
            while (dr.Read())
            {
                T obj = Activator.CreateInstance<T>();
                foreach (var prop in props)
                {
                    var val =
                      dr.GetValue(colMapping[prop.Name.ToLower()].ColumnOrdinal.Value);
                    if (prop.PropertyType.Name.IndexOf("Int") > -1)
                    {
                        if (val != null && val != "")
                        {
                            if (prop.PropertyType.Name == "Int64")
                                prop.SetValue(obj, val == DBNull.Value ? 0 : Convert.ToInt64(val));
                            else
                                prop.SetValue(obj, val == DBNull.Value ? 0 : Convert.ToInt32(val));

                        }
                        else
                        {
                            prop.SetValue(obj, 0);
                        }
                    }
                    else
                    {
                        prop.SetValue(obj, val == DBNull.Value ? null : val);
                    }
                }
                objList.Add(obj);
            }
        }
        return objList;
    }

    /// <summary>
    /// Execute Stored Procedure
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="command"></param>
    /// <returns></returns>
    public static IEnumerable<dynamic> ExecuteStoredProc<T>(this DbCommand command)
    {
        List<string> Columns = new List<string>();
        using (command)
        {
            if (command.Connection.State == System.Data.ConnectionState.Closed)
                command.Connection.Open();
            try
            {
                command.CommandTimeout = 500;
                using (var dataReader = command.ExecuteReader())
                {
                    Columns = Enumerable.Range(0, dataReader.FieldCount).Select(dataReader.GetName).ToList();

                    List<dynamic> MyDynamic = new List<dynamic>();
                    while (dataReader.Read())
                    {
                        var row = new ExpandoObject() as IDictionary<string, object>;

                        for (var fieldCount = 0; fieldCount < dataReader.FieldCount; fieldCount++)
                        {
                            row.Add(dataReader.GetName(fieldCount), dataReader[fieldCount]);
                        }

                        MyDynamic.Add(row);
                    }
                    return MyDynamic;
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
            finally
            {
                command.Connection.Close();
            }
        }
    }

    /// <summary>
    /// Execute Stored Procedure With Return List
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="command"></param>
    /// <returns></returns>
    public static async Task<List<T>> ExecuteStoredProcWithReturnList<T>(this DbCommand command)
    {
        using (command)
        {
            command.CommandTimeout = 5000;
            if (command.Connection.State == System.Data.ConnectionState.Closed)
                command.Connection.Open();
            try
            {
                using (var reader = await command.ExecuteReaderAsync())
                {
                    return reader.MapToList<T>();
                }
            }
            catch (Exception ex)
            {
                throw new InvalidOperationException(ex.Message);
            }
            finally
            {
                command.Connection.Close();
            }
        }
    }
}
