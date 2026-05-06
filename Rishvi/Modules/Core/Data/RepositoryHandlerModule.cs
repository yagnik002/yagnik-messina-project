using Rishvi.Modules.Core.Aws;

namespace Rishvi.Modules.Core.Data;

/// <summary>
/// Repository Handler Module
/// </summary>
internal class RepositoryHandlerModule : Module
{
    protected override void Load(ContainerBuilder builder)
    {
        builder.RegisterType<SqlContext>().AsSelf();
        builder.RegisterType<UnitOfWork>().As<IUnitOfWork>().InstancePerLifetimeScope();
        builder.RegisterGeneric(typeof(Repository<>)).As(typeof(IRepository<>));
        builder.RegisterType<DapperRepository>().As<IDapperRepository>();

        builder.RegisterAssemblyTypes(System.Reflection.Assembly.GetExecutingAssembly())
               .Where(t => t.Name.EndsWith("Service"))
               .AsImplementedInterfaces();

        builder.RegisterAssemblyTypes(System.Reflection.Assembly.GetExecutingAssembly())
               .Where(t => t.Name.EndsWith("MappingProfile"))
               .InstancePerRequest();

        builder.RegisterAssemblyTypes(System.Reflection.Assembly.GetExecutingAssembly())
               .Where(t => t.Name.EndsWith("Validator"))
               .InstancePerLifetimeScope();

        builder.RegisterAssemblyTypes(System.Reflection.Assembly.GetExecutingAssembly())
               .Where(t => t.Name.EndsWith("Notification"))
               .InstancePerLifetimeScope();
        builder.RegisterType<AwsS3>();
        builder.RegisterType<AwsSqsHelper>();
    }
}
