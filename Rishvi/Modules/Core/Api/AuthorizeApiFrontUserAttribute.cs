using System.IdentityModel.Tokens.Jwt;

using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.IdentityModel.Tokens;

using Rishvi.Modules.Core.Authorization;

namespace Rishvi.Modules.Core.Api;

/// <summary>
/// Authorize Api Front User
/// </summary>
public class AuthorizeApiFrontUserAttribute : TypeFilterAttribute
{
    public AuthorizeApiFrontUserAttribute() : base(typeof(ClaimRequirementFilter))
    {
    }

    /// <summary>
    /// Claim Requirement Filter
    /// </summary>
    private class ClaimRequirementFilter : IActionFilter
    {
        private readonly JwtSettings _jwtSettings;
        public ClaimRequirementFilter(IOptions<JwtSettings> jwtSettings)
        {
            _jwtSettings = jwtSettings.Value;
        }

        public void OnActionExecuting(ActionExecutingContext context)
        {
            try
            {
                var request = context.HttpContext.Request;
                var authorizationHeader = request.Headers.Authorization.ToString();
                if (!string.IsNullOrEmpty(authorizationHeader) && authorizationHeader.StartsWith(Auth.AuthHeaderStartWith))
                {
                    var token = authorizationHeader[Auth.AuthHeaderStartWith.Length..];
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

                    var tokenExpiresAt = validatedToken.ValidTo;
                    if (tokenExpiresAt < DateTimeOffset.UtcNow)
                    {
                        context.Result = new ContentResult()
                        {
                            ContentType = "application/json",
                            StatusCode = (int)HttpStatusCode.BadRequest
                        };
                    }
                }
                else
                {
                    context.Result = new ContentResult()
                    {
                        ContentType = "application/json",
                        StatusCode = (int)HttpStatusCode.BadRequest
                    };
                }

            }
            catch (Exception ex)
            {
                context.Result = new ContentResult()
                {
                    Content = JsonConvert.SerializeObject(ex.Message),
                    ContentType = "application/json",
                    StatusCode = (int)HttpStatusCode.BadRequest
                };
            }
        }
        public void OnActionExecuted(ActionExecutedContext context)
        {
        }
    }
}
