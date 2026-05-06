using Hangfire.Dashboard.BasicAuthorization;
using Rishvi.Middleware;

namespace Rishvi;

/// <summary>
/// Extension methods for configuring the application.
/// </summary>
public static class ApplicationBuilderExtension
{
    /// <summary>
    /// Configures the application.
    /// </summary>
    /// <param name="app"></param>
    /// <param name="env"></param>
    public static void Configure(
        this IApplicationBuilder app,
        IWebHostEnvironment env)
    {
        // Routing
        app.UseRouting();

        // Enable CORS
        app.UseCors("AllowAll");

        // Authentication and Authorization
        app.UseAuthentication();
        app.UseAuthorization();

        // Static files
        app.UseStaticFiles();

#if !DEBUG

        // Hangfire server
        app.UseHangfireServer();

        // Hangfire dashboard options
        var options = new DashboardOptions
        {
            Authorization = new[]
            {
                new BasicAuthAuthorizationFilter(new BasicAuthAuthorizationFilterOptions
                {
                    SslRedirect = false,
                    RequireSsl = false,
                    LoginCaseSensitive = true,
                    Users = new []
                    {
                        new BasicAuthAuthorizationUser
                        {
                            Login = "hangfire",
                            PasswordClear = "hangfire"
                        }
                    }
                })
            }
        };

        // Hangfire dashboard
        app.UseHangfireDashboard("/hangfire", options);

        // Hangfire job filters
        GlobalJobFilters.Filters.Add(new AutomaticRetryAttribute { Attempts = 0 });
#endif

        // Swagger middleware, and UI
        app.UseMiddleware<SwaggerBasicAuthMiddleware>();
        app.UseSwagger();
        app.UseSwaggerUI(options =>
            options.SwaggerEndpoint("/swagger/v1/swagger.json", "Rishvi API Services"));
    }
}
