using System.Data.SqlClient;

using Rishvi.Modules.AdminRolePermissions.Models;

namespace Rishvi.Modules.Core.Data.Seed;

/// <summary>
/// Base Seed
/// </summary>
public abstract class BaseSeed : IComparable<BaseSeed>
{
    public int OrderId { get; set; }

    protected readonly SqlContext Context;

    public abstract void Seed();

    protected BaseSeed(SqlContext context)
    {
        Context = context;
    }

    /// <summary>
    /// Compare To
    /// </summary>
    /// <param name="other"></param>
    /// <returns></returns>
    public int CompareTo(BaseSeed other)
    {
        return OrderId.CompareTo(other.OrderId);
    }

    /// <summary>
    /// Update Administrator Role With Permissions
    /// </summary>
    /// <param name="adminPermissionIds"></param>
    protected void UpdateAdministratorRoleWithPermissions(Guid[] adminPermissionIds)
    {
        var administratorRole = Context.Set<AdminRole>().FirstOrDefault(w => w.SystemName == "administrator");
        if (administratorRole == null)
        {
            return;
        }

        var adminRolesAdminPermissions = AdminRole.AddPermissionsToRole(administratorRole, adminPermissionIds);
        Context.Set<AdminRolesAdminPermissions>().AddRange(adminRolesAdminPermissions);
        Context.SaveChanges();
    }

    /// <summary>
    /// Update Administrator Role With Permissions
    /// </summary>
    /// <param name="categoryPermissions"></param>
    protected void UpdateAdministratorRoleWithPermissions(AdminPermission[] categoryPermissions)
    {
        UpdateAdministratorRoleWithPermissions(categoryPermissions.Select(s => s.Id).ToArray());
    }

    /// <summary>
    /// Update Administrator Role With Permissions
    /// </summary>
    /// <param name="categoryPermission"></param>
    protected void UpdateAdministratorRoleWithPermissions(AdminPermission categoryPermission)
    {
        UpdateAdministratorRoleWithPermissions([categoryPermission.Id]);
    }

    /// <summary>
    /// Is Exists Table
    /// </summary>
    /// <param name="tableName"></param>
    /// <returns></returns>
    protected bool IsExistsTable(string tableName)
    {
        using var command = Context.Database.GetDbConnection().CreateCommand();
        command.CommandText = @"
                IF EXISTS (SELECT 1 FROM sys.tables WHERE [name] = @tableName)
                BEGIN
                    SELECT 1
                END
                ELSE
                BEGIN
                    SELECT 0
                END;
            ";
        command.Parameters.Add(new SqlParameter("@tableName", tableName));
        Context.Database.OpenConnection();
        bool result = (int)command.ExecuteScalar() == 1;
        if (!result)
        {
            Console.WriteLine("");
            Console.WriteLine("===> Start Spinx Comment");
            Console.WriteLine("=> This table '" + tableName + "' does not exists into Database.");
            Console.WriteLine("=> Please again execute Package Manager Console command for seed data: update-database");
            Console.WriteLine("===> End Spinx Comment");
            Console.WriteLine("");
        }

        return result;
    }

    /// <summary>
    /// Read File
    /// </summary>
    /// <param name="moduleName"></param>
    /// <param name="fileName"></param>
    /// <returns></returns>
    protected static string ReadFile(string moduleName, string fileName)
    {
        return File.ReadAllText(Path.Combine(Directory.GetCurrentDirectory(), $@"Modules\{moduleName}\Data\Seed\Templates", fileName));
    }
}
