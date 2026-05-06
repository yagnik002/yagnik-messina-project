using System.Reflection;

namespace Rishvi.Modules.Core.Data;

/// <summary>
/// Sql Context
/// </summary>
public class SqlContext : DbContext
{
    public SqlContext(DbContextOptions<SqlContext> context) : base(context)
    {
    }

    // ShopifyProductReport Module DbSets
    public DbSet<ShopifyProductReport.Models.ShopifyProductTaggingRule> ShopifyProductTaggingRules { get; set; }
    public DbSet<ShopifyProductReport.Models.ShopifyProcessData> ShopifyProcessData { get; set; }
    public DbSet<ShopifyProductReport.Models.ShopifyProcessQueue> ShopifyProcessQueue { get; set; }

    /// <summary>
    /// On Model Creating
    /// </summary>
    /// <param name="modelBuilder"></param>
    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.ShadowProperties();
        base.OnModelCreating(modelBuilder);

        // Interface that all of our Entity maps implement
        var mappingInterface = typeof(IEntityTypeConfiguration<>);

        // Types that do entity mapping
        var mappingTypes = typeof(SqlContext).GetTypeInfo().Assembly.GetTypes()
            .Where(x => x.GetInterfaces().Any(y => y.GetTypeInfo().IsGenericType && y.GetGenericTypeDefinition() == mappingInterface));

        // Get the generic Entity method of the ModelBuilder type
        var entityMethod = typeof(ModelBuilder)
            .GetMethods()
            .Single(x => x.Name == "Entity" &&
                    x.IsGenericMethod &&
                    x.ReturnType.Name == "EntityTypeBuilder`1");

        foreach (var mappingType in mappingTypes)
        {
            // Get the type of entity to be mapped
            var genericTypeArg = mappingType.GetInterfaces().Single().GenericTypeArguments.Single();

            // Get the method modelBuilder.Entity<TEntity>
            var genericEntityMethod = entityMethod.MakeGenericMethod(genericTypeArg);

            // Invoke modelBuilder.Entity<TEntity> to get a modelBuilder for the entity to be mapped
            var entityBuilder = genericEntityMethod.Invoke(modelBuilder, null);

            // Create the mapping type and do the mapping
            var mapper = Activator.CreateInstance(mappingType);
            mapper.GetType().GetMethod("Map").Invoke(mapper, [entityBuilder]);
        }
    }

    #region SaveChanges

    /// <summary>
    /// Save Changes
    /// </summary>
    /// <returns></returns>
    public override int SaveChanges()
    {
        TimestampUpdate();
        try
        {
            return base.SaveChanges();
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }

    /// <summary>
    /// Save Changes Async
    /// </summary>
    /// <param name="cancellationToken"></param>
    /// <returns></returns>
    public override async Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
    {
        await Task.Run(TimestampUpdate, cancellationToken);
        try
        {
            return await base.SaveChangesAsync(cancellationToken);
        }
        catch (Exception ex)
        {
            throw new InvalidOperationException(ex.Message);
        }
    }

    /// <summary>
    /// Timestamp Update
    /// </summary>
    private void TimestampUpdate()
    {
        foreach (var history in ChangeTracker.Entries()
            .Where(e => e.Entity is IModificationHistory &&
                        (e.State == EntityState.Added || e.State == EntityState.Modified))
            .Select(e => e.Entity as IModificationHistory))
        {
            if (history == null)
            {
                continue;
            }

            history.UpdatedAt = DateTime.Now;

            if (history.CreatedAt == DateTime.MinValue)
            {
                history.CreatedAt = DateTime.Now;
            }
        }
    }
    #endregion
}
