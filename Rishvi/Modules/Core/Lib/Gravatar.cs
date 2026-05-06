using System.Security.Cryptography;

namespace Rishvi.Modules.Core.Lib;

/// <summary>
/// Provides methods to get Gravatar URLs.
/// </summary>
public static class Gravatar
{
    /// <summary>
    /// Gets the Gravatar URL for the specified email and size.
    /// </summary>
    /// <param name="email">The email address to get the Gravatar for.</param>
    /// <param name="size">The size of the Gravatar image. Default is 30.</param>
    /// <returns>The Gravatar URL.</returns>
    public static string Get(string email, int size = 30)
    {
        return $"https://www.gravatar.com/avatar/{Hash(email)}?size=30&d=mm";
    }

    /// <summary>
    /// Computes the MD5 hash of the specified email.
    /// </summary>
    /// <param name="email">The email address to hash.</param>
    /// <returns>The MD5 hash of the email.</returns>
    private static string Hash(string email)
    {
        var md5Hasher = MD5.Create();

        var data = md5Hasher.ComputeHash(Encoding.Default.GetBytes(email));

        var sBuilder = new StringBuilder();

        foreach (var t in data)
        {
            sBuilder.Append(t.ToString("x2"));
        }

        return sBuilder.ToString();
    }
}
