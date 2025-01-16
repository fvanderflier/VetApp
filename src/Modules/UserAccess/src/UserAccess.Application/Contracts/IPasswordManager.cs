namespace UserAccess.Application.Contracts;

public interface IPasswordManager
{
    /// <summary>
    /// Hashes a password using HMACSHA512 with a salt.
    /// </summary>
    /// <param name="password">The password to hash.</param>
    /// <returns>The hashed password with the salt prepended, encoded in Base64.</returns>
    public string HashPassword(string password);
    
    /// <summary>
    /// Verifies a password against a stored hash.
    /// </summary>
    /// <param name="password">The password to verify.</param>
    /// <param name="storedHash">The stored hashed password with the salt prepended.</param>
    /// <returns>True if the password matches the stored hash; otherwise, false.</returns>
    public bool VerifyPassword(string password, string storedHash);
}