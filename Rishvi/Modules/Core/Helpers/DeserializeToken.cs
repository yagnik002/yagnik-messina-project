using System.IdentityModel.Tokens.Jwt;

namespace Rishvi.Modules.Core.Helpers;

/// <summary>
/// This class is used to deserialize the token.
/// </summary>
public static class DeserializeToken
{
    /// <summary>
    /// Gets the logged in user id.
    /// </summary>
    /// <param name="header"></param>
    /// <returns></returns>
    public static Guid GetLoggedInUserId(
        IHeaderDictionary header)
    {
        var token = header
            .Authorization
            .ToString()
            .Replace("Bearer ", "");

        var handler = new JwtSecurityTokenHandler();

        var jwtSecurityToken = handler
            .ReadJwtToken(token);

        var uId = jwtSecurityToken
            .Claims
            .First(claim => claim.Type == "id").Value;

        return Guid.Parse(uId);
    }
}
