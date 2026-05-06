using System.IdentityModel.Tokens.Jwt;

using Hangfire.Annotations;
using Hangfire.Dashboard;

using Microsoft.IdentityModel.Tokens;

using Rishvi.Modules.Core.Authorization;

namespace Rishvi.Modules.Core.Api;

/// <summary>
/// An authorization attribute for scheduling jobs in Hangfire dashboard.
/// </summary>
public class SchedulerJobAuthorizationAttribute : IDashboardAuthorizationFilter
{
    private readonly JwtSettings _jwtSettings;
    private readonly string _permission;
    private static readonly string _hangFireCookieName = "HangFireCookie";
    private static readonly string _permissions = "permissions";

    /// <summary>
    /// Initializes a new instance of the <see cref="SchedulerJobAuthorizationAttribute"/> class.
    /// </summary>
    /// <param name="jwtSettings">The JWT settings used for token validation.</param>
    /// <param name="permission">The required permission to authorize the job.</param>
    public SchedulerJobAuthorizationAttribute(JwtSettings jwtSettings, string permission)
    {
        _jwtSettings = jwtSettings;
        _permission = permission;
    }

    /// <summary>
    /// Authorizes the request based on the JWT token in the Hangfire cookie.
    /// </summary>
    /// <param name="context">The dashboard context.</param>
    /// <returns>True if the request is authorized; otherwise, false.</returns>
    public bool Authorize([NotNull] DashboardContext context)
    {
        var request = context.GetHttpContext().Request;

        var token = request.Cookies[_hangFireCookieName];
        if (!string.IsNullOrEmpty(token))
        {
            var key = Encoding.ASCII.GetBytes(_jwtSettings.SecretKey);
            var tokenHandler = new JwtSecurityTokenHandler();
            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false,
                ClockSkew = TimeSpan.Zero,
                ValidateLifetime = false
            }, out SecurityToken validatedToken);

            var jwtToken = (JwtSecurityToken)validatedToken;
            var tokenExpiresAt = jwtToken.ValidTo;
            if (tokenExpiresAt < DateTimeOffset.UtcNow)
            {
                return false;
            }
            else if (!jwtToken.Claims.Any(claim => claim.Type == _permissions))
            {
                return false;
            }
            else
            {
                var jwtPermissions = JsonConvert.DeserializeObject<string[]>(jwtToken.Claims.First(claim => claim.Type == _permissions).Value);
                return jwtPermissions.Contains(_permission);
            }
        }
        else
        {
            return false;
        }
    }
}
