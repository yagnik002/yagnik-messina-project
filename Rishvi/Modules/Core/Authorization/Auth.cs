using System.IdentityModel.Tokens.Jwt;

using Microsoft.IdentityModel.Tokens;

namespace Rishvi.Modules.Core.Authorization;

public static class Auth
{
    public const string AuthHeaderStartWith = "Bearer ";

    /// <summary>
    /// Logged In User
    /// </summary>
    /// <param name="request"></param>
    /// <param name="jwtSettings"></param>
    /// <returns></returns>
    public static AuthUser LoggedInUser(this HttpRequest request, JwtSettings jwtSettings)
    {
        try
        {
            var token = request.GetHeader("Authorization")[AuthHeaderStartWith.Length..];
            return VerifyAndGetLoggedInUser(token, jwtSettings);
        }
        catch
        {
            return null;
        }
    }

    /// <summary>
    /// Verify And Get Logged In User
    /// </summary>
    /// <param name="token"></param>
    /// <param name="jwtSettings"></param>
    /// <returns></returns>
    private static AuthUser VerifyAndGetLoggedInUser(string token, JwtSettings jwtSettings)
    {
        try
        {
            
            var key = Encoding.ASCII.GetBytes(jwtSettings.SecretKey);
            var tokenHandler = new JwtSecurityTokenHandler();

            tokenHandler.ValidateToken(token, new TokenValidationParameters
            {
                ValidateIssuerSigningKey = true,
                IssuerSigningKey = new SymmetricSecurityKey(key),
                ValidateIssuer = false,
                ValidateAudience = false,
                ClockSkew = TimeSpan.Zero
            }, out SecurityToken validatedToken);

            var jwtToken = (JwtSecurityToken)validatedToken;

            var user = new AuthUser();

            var dicClaim = jwtToken.Claims.GroupBy(claim => claim.Type) // Desired Key
            .ToDictionary(group => group.Key, group => group.Last());

            user.Name = dicClaim["name"].Value;
            user.Email = dicClaim["email"].Value;
            user.Id = Convert.ToInt32(dicClaim["id"].Value);

            return user;
        }
        catch (Exception)
        {
            return new AuthUser();
        }
    }
}

/// <summary>
/// HttpRequest Extension
/// </summary>
public static class HttpRequestExtension
{
    /// <summary>
    /// Get Header
    /// </summary>
    /// <param name="request"></param>
    /// <param name="key"></param>
    /// <returns></returns>
    public static string GetHeader(this HttpRequest request, string key)
    {
        return request
            .Headers
            .FirstOrDefault(x => x.Key == key).Value
            .FirstOrDefault();
    }
}

public class AuthUser
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Email { get; set; }
}
