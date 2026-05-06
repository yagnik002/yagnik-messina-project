using Amazon.S3;

using Microsoft.IdentityModel.Tokens;

using Newtonsoft.Json.Serialization;

using Rishvi.Modules.Cache.Services;
using Rishvi.Modules.SyncData.Services;

namespace Rishvi;

/// <summary>
/// Service Collection Extension
/// </summary>
public static class ServiceCollectionExtension
{
    /// <summary>
    /// Configures the application services
    /// </summary>
    /// <param name="services"></param>
    /// <param name="configuration"></param>
    /// <param name="environmentName"></param>
    public static async Task ConfigureServices(
        this IServiceCollection services,
        IConfiguration configuration,
        string environmentName)
    {
        #region Configurations from AWS and AppSettings

        Console.WriteLine($@"Messina Back-end is fetching parameters from AWS at {DateTime.UtcNow}...");

        var configsFromAws = await AWSParameter.GetAppParametersAsync($"Messina/{environmentName}");

        // ConnectionStrings -> Connection and EbayDataConnection
        services
            .AddOptions<ConnectionStringSettings>()
            .Bind(configuration.GetSection(ConnectionStringSettings.Key))
            .Configure((options) =>
            {
                if (configsFromAws.TryGetValue(
                        ConnectionStringSettings.ConnectionKey,
                        out var connectionValue)
                    && !string.IsNullOrEmpty(connectionValue))
                {
                    options.Connection = connectionValue;
                }

                if (configsFromAws.TryGetValue(
                        ConnectionStringSettings.EbayDataConnectionKey,
                        out var eBayDataConnectionValue)
                    && !string.IsNullOrEmpty(eBayDataConnectionValue))
                {
                    options.EbayDataConnection = eBayDataConnectionValue;
                }
            })
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // JWT ->  Issuer, SecretKey, and TokenLifeTime
        services
            .AddOptions<JwtSettings>()
            .Bind(configuration.GetSection(JwtSettings.Key))
            .Configure((options) =>
            {
                if (configsFromAws.TryGetValue(
                        JwtSettings.SecretKeyKey,
                        out var secretKeyValue)
                    && !string.IsNullOrEmpty(secretKeyValue))
                {
                    options.SecretKey = secretKeyValue;
                }

                if (configsFromAws.TryGetValue(
                        JwtSettings.IssuerKey,
                        out var issuerValue)
                    && !string.IsNullOrEmpty(issuerValue))
                {
                    options.Issuer = issuerValue;
                }
            })
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Mail -> FromName, FromEmail, ContactEmail, Host, Username, and Password
        services
            .AddOptions<MailSettings>()
            .Bind(configuration.GetSection(MailSettings.Key))
            .Configure(options =>
            {
                if (configsFromAws.TryGetValue(
                        MailSettings.FormNameKey,
                        out var fromNameValue)
                    && !string.IsNullOrEmpty(fromNameValue))
                {
                    options.FromName = fromNameValue;
                }

                if (configsFromAws.TryGetValue(
                        MailSettings.FormEmailKey,
                        out var fromEmailValue)
                    && !string.IsNullOrEmpty(fromEmailValue))
                {
                    options.FromEmail = fromEmailValue;
                }

                if (configsFromAws.TryGetValue(
                        MailSettings.ContactEmailKey,
                        out var contactEmailValue)
                    && !string.IsNullOrEmpty(contactEmailValue))
                {
                    options.ContactEmail = contactEmailValue;
                }

                if (configsFromAws.TryGetValue(
                        MailSettings.HostKey,
                        out var hostValue)
                    && !string.IsNullOrEmpty(hostValue))
                {
                    options.Host = hostValue;
                }

                if (configsFromAws.TryGetValue(
                        MailSettings.UsernameKey,
                        out var usernameValue)
                    && !string.IsNullOrEmpty(usernameValue))
                {
                    options.Username = usernameValue;
                }

                if (configsFromAws.TryGetValue(
                        MailSettings.PasswordKey,
                        out var passwordValue)
                    && !string.IsNullOrEmpty(passwordValue))
                {
                    options.Password = passwordValue;
                }
            })
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // FTP -> Server, User, Password
        services
            .AddOptions<FtpSettings>()
            .Bind(configuration.GetSection(FtpSettings.Key))
            .Configure(options =>
            {
                if (configsFromAws.TryGetValue(
                        FtpSettings.FtpServerKey,
                        out var serverValue)
                    && !string.IsNullOrEmpty(serverValue))
                {
                    options.FtpServer = serverValue;
                }

                if (configsFromAws.TryGetValue(
                        FtpSettings.FtpUserKey,
                        out var userValue)
                    && !string.IsNullOrEmpty(userValue))
                {
                    options.FtpUser = userValue;
                }

                if (configsFromAws.TryGetValue(
                        FtpSettings.FtpPasswordKey,
                        out var passwordValue)
                    && !string.IsNullOrEmpty(passwordValue))
                {
                    options.FtpPassword = passwordValue;
                }
            })
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // AWS -> BucketName, S3BucketUrl, AccessKey, CloudFrontImageUrl, SqsUrl, and ImaginaryGenerationSQSUrl
        services
            .AddOptions<AwsSettings>()
            .Bind(configuration.GetSection(AwsSettings.Key))
            .Configure(options =>
            {
                if (configsFromAws.TryGetValue(
                        AwsSettings.AwsBucketNameKey,
                        out var bucketValue)
                    && !string.IsNullOrEmpty(bucketValue))
                {
                    options.AwsBucketName = bucketValue;
                }

                if (configsFromAws.TryGetValue(
                        AwsSettings.AwsS3BucketUrlKey,
                        out var bucketUrlValue)
                    && !string.IsNullOrEmpty(bucketUrlValue))
                {
                    options.AwsS3BucketUrl = bucketUrlValue;
                }

                if (configsFromAws.TryGetValue(
                        AwsSettings.AwsAccessKeyKey,
                        out var accessKeyValue)
                    && !string.IsNullOrEmpty(accessKeyValue))
                {
                    options.AwsAccessKey = accessKeyValue;
                }

                if (configsFromAws.TryGetValue(
                        AwsSettings.CloudfrontImageUrlKey,
                        out var cloudFrontImageUrlValue)
                    && !string.IsNullOrEmpty(cloudFrontImageUrlValue))
                {
                    options.CloudfrontImageUrl = cloudFrontImageUrlValue;
                }

                if (configsFromAws.TryGetValue(
                        AwsSettings.AwsSqsUrlKey,
                        out var sqlUrlValue)
                    && !string.IsNullOrEmpty(sqlUrlValue))
                {
                    options.AwsSqsUrl = sqlUrlValue;
                }

                if (configsFromAws.TryGetValue(
                        AwsSettings.ImaginaryGenerationSqsUrlKey,
                        out var imaginaryGenerationSqsUrlValue)
                    && !string.IsNullOrEmpty(imaginaryGenerationSqsUrlValue))
                {
                    options.ImaginaryGenerationSqsUrl = imaginaryGenerationSqsUrlValue;
                }
            })
            .ValidateDataAnnotations()
            .ValidateOnStart();

        services
            .AddOptions<ShopifySettings>()
            .Bind(configuration.GetSection(ShopifySettings.Key))
            .Configure(options =>
            {
                if (configsFromAws.TryGetValue(
                        ShopifySettings.DomainKey,
                        out var domain)
                    && !string.IsNullOrEmpty(domain))
                {
                    options.Domain = domain;
                }

                if (configsFromAws.TryGetValue(
                        ShopifySettings.AdminTokenKey,
                        out var adminToken)
                    && !string.IsNullOrEmpty(adminToken))
                {
                    options.AdminToken = adminToken;
                }
            })
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Linnworks -> ApplicationId, ApplicationSecret, and Token
        services
            .AddOptions<LinnworkAppCredentialSettings>()
            .Bind(configuration.GetSection(LinnworkAppCredentialSettings.Key))
            .Configure(options =>
            {
                if (configsFromAws.TryGetValue(
                        LinnworkAppCredentialSettings.ApplicationIdKey,
                        out var applicationIdValue)
                    && !string.IsNullOrEmpty(applicationIdValue))
                {
                    options.ApplicationId = applicationIdValue;
                }

                if (configsFromAws.TryGetValue(
                        LinnworkAppCredentialSettings.ApplicationSecretKey,
                        out var secretValue)
                    && !string.IsNullOrEmpty(secretValue))
                {
                    options.ApplicationSecret = secretValue;
                }

                if (configsFromAws.TryGetValue(
                        LinnworkAppCredentialSettings.TokenKey,
                        out var tokenValue)
                    && !string.IsNullOrEmpty(tokenValue))
                {
                    options.Token = tokenValue;
                }
            })
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // RemoveBackground -> ImageryAdditionEndpoint, EndPointBaseAddress1, EndPointBaseAddress2, ImageryAdditionEndPointBaseAddress, EndPoint, ResizeEndpoint, and CropEndpoint
        services
            .AddOptions<RemoveBackgroundSettings>()
            .Bind(configuration.GetSection(RemoveBackgroundSettings.Key))
            .Configure(options =>
            {
                if (configsFromAws.TryGetValue(
                        RemoveBackgroundSettings.ImageryAdditionEndpointKey,
                        out var imageryAdditionEndpointValue)
                    && !string.IsNullOrEmpty(imageryAdditionEndpointValue))
                {
                    options.ImageryAdditionEndpoint = imageryAdditionEndpointValue;
                }

                if (configsFromAws.TryGetValue(
                        RemoveBackgroundSettings.EndPointBaseAddress1Key,
                        out var endPointBaseAddress1Value)
                    && !string.IsNullOrEmpty(endPointBaseAddress1Value))
                {
                    options.EndPointBaseAddress1 = endPointBaseAddress1Value;
                }

                if (configsFromAws.TryGetValue(
                        RemoveBackgroundSettings.EndPointBaseAddress2Key,
                        out var endPointBaseAddress2Value)
                    && !string.IsNullOrEmpty(endPointBaseAddress2Value))
                {
                    options.EndPointBaseAddress2 = endPointBaseAddress2Value;
                }

                if (configsFromAws.TryGetValue(
                        RemoveBackgroundSettings.EnhanceImageAddressKey,
                        out var enhanceddress)
                    && !string.IsNullOrEmpty(enhanceddress))
                {
                    options.EnhanceImageAddress = enhanceddress;
                }

                if (configsFromAws.TryGetValue(
                        RemoveBackgroundSettings.ImageryAdditionEndPointBaseAddressKey,
                        out var imageryAdditionEndPointBaseAddressValue)
                    && !string.IsNullOrEmpty(imageryAdditionEndPointBaseAddressValue))
                {
                    options.ImageryAdditionEndPointBaseAddress = imageryAdditionEndPointBaseAddressValue;
                }

                if (configsFromAws.TryGetValue(
                        RemoveBackgroundSettings.EndPointKey,
                        out var endPointValue)
                    && !string.IsNullOrEmpty(endPointValue))
                {
                    options.EndPoint = endPointValue;
                }

                if (configsFromAws.TryGetValue(
                        RemoveBackgroundSettings.ResizeEndpointKey,
                        out var resizeEndpointValue)
                    && !string.IsNullOrEmpty(resizeEndpointValue))
                {
                    options.ResizeEndpoint = resizeEndpointValue;
                }

                if (configsFromAws.TryGetValue(
                        RemoveBackgroundSettings.CropEndpointKey,
                        out var cropEndpointValue)
                    && !string.IsNullOrEmpty(cropEndpointValue))
                {
                    options.CropEndpoint = cropEndpointValue;
                }
            })
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // EbayScrapeApi
        services
            .AddOptions<EbayScrapeApiSettings>()
            .Bind(configuration.GetSection(EbayScrapeApiSettings.Key))
            .Configure(options =>
            {
                if (configsFromAws.TryGetValue(
                        EbayScrapeApiSettings.Key,
                        out var ebayScrapeApiUrlValue)
                    && !string.IsNullOrEmpty(ebayScrapeApiUrlValue))
                {
                    options.EbayScrapeApiUrl = ebayScrapeApiUrlValue;
                }
            })
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // Aistetic -> Url, Domain, ApiKey
        services
            .AddOptions<AisteticSettings>()
            .Bind(configuration.GetSection(AisteticSettings.Key))
            .Configure(options =>
            {
                if (configsFromAws.TryGetValue(
                        AisteticSettings.UrlKey,
                        out var urlValue)
                    && !string.IsNullOrEmpty(urlValue))
                {
                    options.Url = urlValue;
                }

                if (configsFromAws.TryGetValue(
                        AisteticSettings.DomainKey,
                        out var domainValue)
                    && !string.IsNullOrEmpty(domainValue))
                {
                    options.Domain = domainValue;
                }

                if (configsFromAws.TryGetValue(
                        AisteticSettings.ApiKeyKey,
                        out var apiKeyValue)
                    && !string.IsNullOrEmpty(apiKeyValue))
                {
                    options.ApiKey = apiKeyValue;
                }

                if (configsFromAws.TryGetValue(
                        AisteticSettings.InternalTaggingApiUrlKey,
                        out var internalTaggingApiUrlValue)
                    && !string.IsNullOrEmpty(internalTaggingApiUrlValue))
                {
                    options.InternalTaggingApiUrl = internalTaggingApiUrlValue;
                }
            })
            .ValidateDataAnnotations()
            .ValidateOnStart();
        
        // ElasticsearchSettings -> Uri, ApplicationName
        services
            .AddOptions<ElasticsearchSettings>()
            .Bind(configuration.GetSection(ElasticsearchSettings.Key))
            .Configure(options =>
            {
                if (configsFromAws.TryGetValue(
                        ElasticsearchSettings.UriKey,
                        out var uriValue)
                    && !string.IsNullOrEmpty(uriValue))
                {
                    options.Uri = uriValue;
                }

                if (configsFromAws.TryGetValue(
                        ElasticsearchSettings.ApplicationNameKey,
                        out var applicationNameValue)
                    && !string.IsNullOrEmpty(applicationNameValue))
                {
                    options.ApplicationName = applicationNameValue;
                }
            })
            .ValidateDataAnnotations()
            .ValidateOnStart();

        // EbayApi -> TokenUrl, ApiUrl, ClientId, ClientSecret
        services
            .AddOptions<EbayApiSettings>()
            .Bind(configuration.GetSection(EbayApiSettings.Key))
            .Configure(options =>
            {
                if (configsFromAws.TryGetValue(
                        EbayApiSettings.TokenUrlKey,
                        out var tokenUrlValue)
                    && !string.IsNullOrEmpty(tokenUrlValue))
                {
                    options.TokenUrl = tokenUrlValue;
                }

                if (configsFromAws.TryGetValue(
                        EbayApiSettings.ApiUrlKey,
                        out var apiUrlValue)
                    && !string.IsNullOrEmpty(apiUrlValue))
                {
                    options.ApiUrl = apiUrlValue;
                }

                if (configsFromAws.TryGetValue(
                        EbayApiSettings.ClientIdKey,
                        out var clientIdValue)
                    && !string.IsNullOrEmpty(clientIdValue))
                {
                    options.ClientId = clientIdValue;
                }

                if (configsFromAws.TryGetValue(
                        EbayApiSettings.ClientSecretKey,
                        out var clientSecretValue)
                    && !string.IsNullOrEmpty(clientSecretValue))
                {
                    options.ClientSecret = clientSecretValue;
                }
            })
            .ValidateDataAnnotations()
            .ValidateOnStart();
            
        Console.WriteLine($@"Messina Back-end completed fetching parameters from AWS at {DateTime.UtcNow}...");

        #endregion

        var serviceProvider = services.BuildServiceProvider();
        var connectionStrings = serviceProvider.GetRequiredService<IOptions<ConnectionStringSettings>>().Value;
        var jwtSettings = serviceProvider.GetRequiredService<IOptions<JwtSettings>>().Value;
        var removeBackgroundSettings = serviceProvider.GetRequiredService<IOptions<RemoveBackgroundSettings>>().Value;
        var ebayScrapeApiSettings = serviceProvider.GetRequiredService<IOptions<EbayScrapeApiSettings>>().Value;
        var aisteticSettings = serviceProvider.GetRequiredService<IOptions<AisteticSettings>>().Value;
        var awsSettings = serviceProvider.GetRequiredService<IOptions<AwsSettings>>().Value;

        // Setting Dapper repository connection string
        DapperRepository.ConnectionString = connectionStrings.Connection;

        // Setting SqlContext connection string
        _ = services.AddDbContextPool<SqlContext>(options =>
            options.UseSqlServer(
                connectionStrings.Connection,
                optionsBuilder => optionsBuilder.MigrationsAssembly("Rishvi")));

        // Setup JWT Authentication
        _ = services
            .AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
            .AddJwtBearer(options => options.TokenValidationParameters = new TokenValidationParameters
            {
                ValidateIssuer = true,
                ValidateAudience = true,
                ValidateLifetime = true,
                ValidateIssuerSigningKey = true,
                ValidIssuer = jwtSettings.Issuer,
                ValidAudience = jwtSettings.Issuer,
                IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtSettings.SecretKey))
            });

#if !DEBUG
        _ = services.AddHangfire(config =>
           {
               config.UseSqlServerStorage(connectionStrings.Connection);
               config.UseConsole();
           });
#endif

        // Setup Controllers, EndpointsApiExplorer, MVC, and AddNewtonsoftJson
        _ = services
            .AddMvc(option => option.EnableEndpointRouting = false)
            .AddNewtonsoftJson();

        _ = services.AddControllers().
            AddNewtonsoftJson(options =>
            {
                options.SerializerSettings.ContractResolver = new CamelCasePropertyNamesContractResolver();
            });

        _ = services.AddEndpointsApiExplorer();

        // Setup CORS
        _ = services.AddCors(options => options
            .AddPolicy("AllowAll", p => p
                .AllowAnyOrigin()
                .AllowAnyMethod()
                .AllowAnyHeader()));

        // Setup AutoMapper
        _ = services.AddAutoMapper(typeof(ServiceCollectionExtension));

        // Setup Swagger configuration
        _ = services.AddSwaggerGen(options =>
        {
            options.SwaggerDoc("v1", new Microsoft.OpenApi.Models.OpenApiInfo
            {
                Title = "Rishvi API Services",
                Version = "v1",
                Description = "Serverless Framework Api",
            });

            options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
            {
                Name = "Authorization",
                Type = SecuritySchemeType.ApiKey,
                Scheme = "Bearer",
                BearerFormat = "JWT",
                In = ParameterLocation.Header,
                Description = "JWT Authorization header using the Bearer scheme."
            });

            options.AddSecurityRequirement(new OpenApiSecurityRequirement
            {
                {
                    new OpenApiSecurityScheme
                    {
                        Reference = new OpenApiReference
                        {
                            Type = ReferenceType.SecurityScheme,
                            Id = "Bearer"
                        }
                    },
                    []
                }
            });
        });

        // Setup Memory cache
        _ = services.AddMemoryCache();
        
        services.AddScoped<ICacheService, InMemoryCacheService>();

        services.Configure<ForwardedHeadersOptions>(options =>
        {
            options.KnownProxies.Add(IPAddress.Parse("185.132.39.17:5020"));
        });

        _ = services.AddDefaultAWSOptions(configuration.GetAWSOptions());

        // Setup AWS SQS service
        _ = services.AddAWSService<IAmazonSQS>();

        // Setup HTTP Client for Imagery Addition
        services.AddHttpClient("ImageryAdditionHttpClient", c =>
        {
            c.BaseAddress = new Uri(removeBackgroundSettings.ImageryAdditionEndPointBaseAddress);
        });

        // Setup HTTP Client for Imagery Ebay Scrape
        services.AddHttpClient("EbayScrapeHttpClient", c =>
        {
            c.BaseAddress = new Uri(ebayScrapeApiSettings.EbayScrapeApiUrl);
        });

        // Setup HTTP Client for AIstetic
        services.AddHttpClient("AIsteticClient", c =>
        {
            c.BaseAddress = new Uri(aisteticSettings.Url);
            c.DefaultRequestHeaders.Add("API-KEY", aisteticSettings.ApiKey);
            c.DefaultRequestHeaders.Add("DOMAIN", aisteticSettings.Domain);
        });

        // Setup HTTP Client for InternalTaggingApi
        services.AddHttpClient("InternalTaggingApiClient", c =>
        {
            c.BaseAddress = new Uri(aisteticSettings.InternalTaggingApiUrl);
        });

        // Setup HTTP Client for Teams Webhook
        services.AddHttpClient<TeamsWebhookService>();

        // Setup AIstetic service
        services.AddScoped<AIsteticService>();

        // Setup SyncEbayPrice service
        services.AddScoped<ISyncEbayPriceService, SyncEbayPriceService>();
        
        services.AddSingleton<IAmazonS3>(sp =>
            new AmazonS3Client(awsSettings.AwsAccessKey, awsSettings.AwsSecretKey, Amazon.RegionEndpoint.EUWest2));

        services.AddProblemDetails();
        services.AddExceptionHandler<GlobalExceptionHandler>();

#if !DEBUG
        MigrationExtension.ExecuteMigration(connectionStrings.Connection);
#endif

    }
}
