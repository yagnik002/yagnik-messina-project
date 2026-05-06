using Rishvi.Modules.Core.Helpers;

using System.Data.SqlClient;

namespace Rishvi.Modules.Core.Services;

/// <summary>
/// Service for exporting data based on different modules.
/// </summary>
public class ExportService : IExportService
{
    private readonly ConnectionStringSettings _connectionStringSettings;

    /// <summary>
    /// Initializes a new instance of the <see cref="ExportService"/> class.
    /// </summary>
    /// <param name="connectionStringSettings">The connection strings.</param>
    public ExportService(
        IOptions<ConnectionStringSettings> connectionStringSettings)
    {
        _connectionStringSettings = connectionStringSettings.Value;
    }

    /// <summary>
    /// Exports data asynchronously based on the specified module and lookup master ID.
    /// </summary>
    /// <param name="module">The module name.</param>
    /// <param name="lookUpMasterId">The lookup master ID.</param>
    /// <param name="header">The header dictionary containing authentication information.</param>
    /// <returns>A task that represents the asynchronous operation. The task result contains the export result.</returns>
    public async Task<Result> ExportDataAsync(string module, int lookUpMasterId, IHeaderDictionary header)
    {
        var loggedInUserId = DeserializeToken.GetLoggedInUserId(header);
        DataSet ds = new();

        using (SqlConnection conn = new SqlConnection(_connectionStringSettings.Connection))
        {
            string procedureName = "";
            if (module.ToLower() == "lookups")
                procedureName = "sp_GetLookUps";
            else if (module.ToLower() == "size")
                procedureName = "sp_GetSizes";
            else if (module.ToLower() == "ebaycategory")
                procedureName = "sp_GetEbayCategory";
            else if (module.ToLower() == "studio")
                procedureName = "sp_GetStudio";
            else if (module.ToLower() == "databaseform")
                procedureName = "sp_GetDatabaseForm";
            else if (module.ToLower() == "featurestype")
                procedureName = "sp_GetFeaturesType";
            else if (module.ToLower() == "fabricfit")
                procedureName = "sp_GetFabricFitType";
            else if (module.ToLower() == "itemtype")
                procedureName = "sp_GetItemType";
            else if (module.ToLower() == "categoryoption")
                procedureName = "sp_GetCategoryOption";
            else if (module.ToLower() == "pricesuggestions")
                procedureName = "sp_GetPriceSuggestion";
            else if (module.ToLower() == "expressionfor")
                procedureName = "sp_GetExpressionFor";
            else if (module.ToLower() == "expressionforapplicablefield")
                procedureName = "sp_GetExpressionForApplicableField";
            else if (module.ToLower() == "descriptionlabel")
                procedureName = "sp_GetDescriptionLabel";
            else if (module.ToLower() == "conditioncomment")
                procedureName = "sp_GetConditionComment";
            else if (module.ToLower() == "ebayscrapesetting")
                procedureName = "sp_GetEbayScrapeSetting";
            if (procedureName != null)
            {
                SqlCommand cmd1 = new SqlCommand(procedureName, conn);
                cmd1.CommandType = CommandType.StoredProcedure;
                if (module.ToLower() == "lookups")
                    cmd1.Parameters.AddWithValue("@LookUpMasterId", lookUpMasterId);
                conn.Open();
                SqlDataAdapter da = new SqlDataAdapter();
                da.SelectCommand = cmd1;
                da.Fill(ds);
                conn.Close();
            }
            else
                return await new Result().SetErrorAsync("Invalid module");
        }

        List<dynamic> dynamicDt = ds.Tables[0].ToDynamic();

        var result = await new Result().SetDataAsync(dynamicDt);
        return await Task.FromResult(result);
    }
}
