using System.Reflection;

namespace Rishvi.Modules.Core.Data;

/// <summary>
/// Shadow Builder Extensions
/// </summary>
public static class ShadowBuilderExtensions
{
    /// <summary>
    /// Shadow Properties
    /// </summary>
    /// <param name="modelBuilder"></param>
    public static void ShadowProperties(this ModelBuilder modelBuilder)
    {
        var entityTypes = typeof(SqlContext).GetTypeInfo().Assembly.GetTypes().Where(t => typeof(IModificationHistory).IsAssignableFrom(t) && typeof(IModificationHistory) != t);
        foreach (var tp in entityTypes)
        {
            var method = SetAuditingShadowPropertiesMethodInfo.MakeGenericMethod(tp);
            method.Invoke(modelBuilder, [modelBuilder]);
        }
    }

    /// <summary>
    /// Set Auditing Shadow Properties
    /// </summary>
    private static readonly MethodInfo SetAuditingShadowPropertiesMethodInfo = typeof(ShadowBuilderExtensions).GetMethods(BindingFlags.Public | BindingFlags.Static)
       .Single(t => t.IsGenericMethod && t.Name == "SetAuditingShadowProperties");

    /// <summary>
    /// Set Auditing Shadow Properties
    /// </summary>
    /// <typeparam name="T"></typeparam>
    /// <param name="builder"></param>
    public static void SetAuditingShadowProperties<T>(ModelBuilder builder) where T : class, IModificationHistory
    {
        builder.Entity<T>().Property<DateTime>("CreatedAt").HasDefaultValueSql("GetDate()");
        builder.Entity<T>().Property<DateTime?>("UpdatedAt").HasDefaultValueSql("GetDate()");
    }
}
