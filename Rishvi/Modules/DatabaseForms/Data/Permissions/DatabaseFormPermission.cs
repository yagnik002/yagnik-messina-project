namespace Rishvi.Modules.DatabaseForms.Data.Permissions;

/// <summary>
/// Contains constants representing the various permissions for DatabaseForm operations.
/// </summary>
public static class DatabaseFormPermission
{
	public const string List = "databaseForms";
	public const string Create = "databaseForms.create";
	public const string Edit = "databaseForms.edit";
	public const string Delete = "databaseForms.delete";
	public const string Recover = "databaseForms.recover";
	public const string Export = "databaseForms.export";
	public const string Import = "databaseForms.import";
	public const string DeleteAllImages = "databaseForms.deleteAllImages";
	public const string Archive = "databaseForms.archive";
}