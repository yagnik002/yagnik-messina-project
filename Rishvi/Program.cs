using Rishvi;

Console.WriteLine($@"Messina Back-end is starting at {DateTime.UtcNow}...");

var builder = WebApplication.CreateBuilder(args);

#region Dependency Injection

// Setup environment and configurations
builder
    .Configuration
    .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
    .AddJsonFile($"appsettings.{builder.Environment.EnvironmentName}.json", optional: true, reloadOnChange: true)
    .AddEnvironmentVariables();

// Setup application services
await builder
    .Services
    .ConfigureServices(
        builder.Configuration, 
        builder.Environment.EnvironmentName);

// Setup AutoFac
builder
    .Host
    .UseServiceProviderFactory(new AutofacServiceProviderFactory());

builder
    .Host
    .ConfigureContainer<ContainerBuilder>(
        containerBuilder => containerBuilder.RegisterModule(new RepositoryHandlerModule()));

var env = builder.Environment.EnvironmentName;

// Serilog configuration
builder.Host.UseSerilog((context, services, configuration) =>
{
    var elasticsearchSettings = services.GetRequiredService<IOptions<ElasticsearchSettings>>().Value;
    
    var indexFormat = $"{elasticsearchSettings.ApplicationName?.ToLower()}-{env?.ToLower()}-{DateTime.UtcNow:yyyy.MM}";

    var elasticOptions = new ElasticsearchSinkOptions(new Uri(elasticsearchSettings.Uri!))
    {
        IndexFormat = indexFormat,
        BatchPostingLimit = 50,
        Period = TimeSpan.FromSeconds(5),
        InlineFields = true,
    };
    
    configuration
        .ReadFrom.Configuration(context.Configuration)
        .Enrich.WithCorrelationId()
        .Enrich.WithCorrelationIdHeader("X-Correlation-ID")
        .Enrich.WithEnvironmentName()
        .Enrich.FromLogContext()
        .Enrich.WithMachineName()
        .WriteTo.Console()
        .WriteTo.Elasticsearch(elasticOptions);
});

#endregion

// Build app
var app = builder.Build();

#region Application Pipeline

app.UseExceptionHandler();

// Configure application
app.Configure(builder.Environment);

app.UseMiddleware<CorrelationIdMiddleware>();
app.UseMiddleware<RequestResponseLoggingMiddleware>();

app.UseForwardedHeaders(new ForwardedHeadersOptions
{
    ForwardedHeaders = ForwardedHeaders.XForwardedFor | ForwardedHeaders.XForwardedProto
});

// Map controllers, routes, and default route
app.MapControllers();

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

Console.WriteLine($@"Messina Back-end start-up is completed at {DateTime.UtcNow}...");

app.MapGet("/", () => "Api document for Messina Hembry project!");

// Run the application
app.Run();

#endregion
