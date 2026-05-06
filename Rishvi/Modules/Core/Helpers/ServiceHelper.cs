using System.Dynamic;

namespace Rishvi.Modules.Core.Helpers;

/// <summary>
/// This class is used to provide helper methods for services.
/// </summary>
public static class ServiceHelper
{
    private static readonly string _syncPath = "https://a3t2zbyeaf.execute-api.eu-west-2.amazonaws.com/Prod";
    public static string SyncPath => _syncPath;
}

/// <summary>
/// This class is used to provide helper methods for data table.
/// </summary>
public static class DataTableExtensions
{
    public static List<dynamic> ToDynamic(this DataTable dt)
    {
        var dynamicDt = new List<dynamic>();
        foreach (DataRow row in dt.Rows)
        {
            dynamic dyn = new ExpandoObject();
            dynamicDt.Add(dyn);
            foreach (DataColumn column in dt.Columns)
            {
                var dic = (IDictionary<string, object>)dyn;
                dic[column.ColumnName] = row[column];
            }
        }
        return dynamicDt;
    }
}
