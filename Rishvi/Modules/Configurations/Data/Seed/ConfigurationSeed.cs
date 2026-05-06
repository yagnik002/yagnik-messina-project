using Rishvi.Modules.AdminRolePermissions.Models;
using Rishvi.Modules.Configurations.Data.Permissions;
using Rishvi.Modules.Configurations.Models;
using Rishvi.Modules.Configurations.Models.Configs;

using YamlDotNet.RepresentationModel;

namespace Rishvi.Modules.Configurations.Data.Seed;

/// <summary>
/// Represents the seed data for configuration settings.
/// </summary>
public class ConfigurationSeed : BaseSeed
{
    /// <summary>
    /// Initializes a new instance of the <see cref="ConfigurationSeed"/> class.
    /// </summary>
    /// <param name="context">The SQL context.</param>
    public ConfigurationSeed(SqlContext context) : base(context) { }

    /// <summary>
    /// Seeds the configuration data.
    /// </summary>
    public override void Seed()
    {
        if (!Context.Set<AdminPermission>().Any(w => w.DisplayName == "Settings"))
        {
            CreateAdminPermissions();
        }

        if (Context.Set<Configuration>().Any())
        {
            return;
        }

        MailSetting();
        SiteSetting();
        AnnouncementSetting();

        Context.SaveChanges();
    }

    /// <summary>
    /// Creates the admin permissions for settings.
    /// </summary>
    private void CreateAdminPermissions()
    {
        var listPermission = AdminPermission.Create("Settings", SettingPermission.List);

        Context.Set<AdminPermission>().Add(listPermission);
        Context.SaveChanges();

        var adminPermissionRepository = Context.Set<AdminPermission>().AsQueryable();

        NestedSet.SeedNode(adminPermissionRepository, listPermission);
        Context.Set<AdminPermission>().Update(listPermission);
        Context.SaveChanges();

        var insertUpdateDeletePermissions = AdminPermission.CreateInsertUpdateDelete("Settings",
            SettingPermission.List, listPermission.Id, false, false, true, false);

        Context.Set<AdminPermission>().AddRange(insertUpdateDeletePermissions);
        Context.SaveChanges();

        foreach (var item in insertUpdateDeletePermissions)
        {
            var adminPermissionRepository1 = Context.Set<AdminPermission>().AsQueryable();
            NestedSet.SeedNode(adminPermissionRepository1, item);
            Context.Set<AdminPermission>().Update(listPermission);
            Context.SaveChanges();
        }

        UpdateAdministratorRoleWithPermissions(listPermission);
        UpdateAdministratorRoleWithPermissions(insertUpdateDeletePermissions);
    }

    /// <summary>
    /// Retrieves a YAML node by its setting name.
    /// </summary>
    /// <param name="name">The name of the setting.</param>
    /// <returns>The YAML node.</returns>
    private static YamlNode BySetting(string name)
    {

        var input = File.ReadAllText(Path.Combine(Directory.GetCurrentDirectory(),
            $@"App_Data\settings.yaml"));

        var stringReader = new StringReader(input);

        var yaml = new YamlStream();
        yaml.Load(stringReader);

        return yaml.Documents[0].RootNode[name];
    }

    /// <summary>
    /// Gets the value of a YAML node and converts it to the specified type.
    /// </summary>
    /// <typeparam name="T">The type to convert to.</typeparam>
    /// <param name="node">The YAML node.</param>
    /// <returns>The converted value.</returns>
    private static T GetValue<T>(YamlNode node)
    {
        var value = ((YamlScalarNode)node).Value;
        try
        {
            return (T)Convert.ChangeType(value, typeof(T));
        }
        catch (InvalidCastException)
        {
            return default;
        }
    }

    /// <summary>
    /// Inserts a configuration setting into the context.
    /// </summary>
    /// <param name="context">The SQL context.</param>
    /// <param name="configurationType">The type of configuration.</param>
    /// <param name="value">The value of the configuration.</param>
    private static void Insert(SqlContext context, ConfigurationType configurationType, string value)
    {
        context.Set<Configuration>().Add(new Configuration
        {
            ConfigurationType = configurationType,
            Value = value
        });
    }

    /// <summary>
    /// Seeds the mail settings.
    /// </summary>
    private void MailSetting()
    {
        var node = BySetting("MailSettings");

        var mailSetting = new MailSetting()
        {
            Enabled = GetValue<bool>(node["Enabled"]),
            FromName = GetValue<string>(node["FromName"]),
            FromEmail = GetValue<string>(node["FromEmail"]),
            ContactEmail = GetValue<string>(node["ContactEmail"]),
            Host = GetValue<string>(node["Host"]),
            Port = GetValue<int>(node["Port"]),
            EnableSsl = GetValue<bool>(node["EnableSsl"]),
            IsAuthentication = GetValue<bool>(node["IsAuthentication"]),
            Username = GetValue<string>(node["Username"]),
            Password = GetValue<string>(node["Password"])
        };

        Insert(Context, ConfigurationType.MailSetting, JsonConvert.SerializeObject(mailSetting));
    }

    /// <summary>
    /// Seeds the site settings.
    /// </summary>
    private void SiteSetting()
    {
        var node = BySetting("SiteSetting");

        var socialLinks = new SiteSetting()
        {
            SiteTitle = GetValue<string>(node["SiteTitle"]),
            WebsiteUrl = GetValue<string>(node["WebsiteUrl"])
        };

        Insert(Context, ConfigurationType.SiteSetting, JsonConvert.SerializeObject(socialLinks));
    }

    /// <summary>
    /// Seeds the announcement settings.
    /// </summary>
    private void AnnouncementSetting()
    {
        var ann = new AnnouncementSetting()
        {
            Announcement = "AnnouncementSetting Text"
        };

        Insert(Context, ConfigurationType.Announcement, JsonConvert.SerializeObject(ann));
    }
}
