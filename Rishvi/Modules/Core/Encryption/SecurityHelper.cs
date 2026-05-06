namespace Rishvi.Modules.Core.Encryption;

/// <summary>
/// Provides methods for hashing and verifying passwords using BCrypt with an additional salt.
/// </summary>
public static class SecurityHelper
{
    /// <summary>
    /// Verifies that a plain password, when combined with a salt, matches the encrypted password.
    /// </summary>
    /// <param name="plainPassword">The plain text password to verify.</param>
    /// <param name="encryptedPassword">The encrypted password to compare against.</param>
    /// <param name="salt">The salt used during the encryption process.</param>
    /// <returns>True if the plain password combined with the salt matches the encrypted password; otherwise, false.</returns>
    public static bool VerifyHash(string plainPassword, string encryptedPassword, string salt)
    {
        return BCrypt.Net.BCrypt.Verify(plainPassword + salt, encryptedPassword);
    }

    /// <summary>
    /// Generates a new salt for use in password hashing.
    /// </summary>
    /// <returns>A randomly generated salt.</returns>
    public static string GenerateSalt()
    {
        return BCrypt.Net.BCrypt.GenerateSalt();
    }

    /// <summary>
    /// Generates a hashed password using the provided plain text password and salt.
    /// </summary>
    /// <param name="password">The plain text password to hash.</param>
    /// <param name="salt">The salt to use in the hashing process.</param>
    /// <returns>The hashed password.</returns>
    public static string GenerateHash(string password, string salt)
    {
        return BCrypt.Net.BCrypt.HashPassword(password + salt);
    }
}
