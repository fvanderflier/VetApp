using System.Security.Cryptography;
using System.Text;

using UserAccess.Application.Contracts;

namespace UserAccess.Infrastructure;

public class PasswordManager : IPasswordManager
{
    private const int SaltSize = 16; // 128-bit
    private const int HashSize = 64; // 512-bit
    
    /// <inheritdoc />
    public string HashPassword(string password)
    {
        // Generate a salt
#pragma warning disable SYSLIB0023
        using (var rng = new RNGCryptoServiceProvider())
#pragma warning restore SYSLIB0023
        {
            byte[] salt = new byte[SaltSize];
            rng.GetBytes(salt);

            // Compute the hash using HMACSHA512
            using (var hmac = new HMACSHA512(salt))
            {
                byte[] hash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));

                // Combine salt and hash
                byte[] hashBytes = new byte[SaltSize + HashSize];
                Array.Copy(salt, 0, hashBytes, 0, SaltSize);
                Array.Copy(hash, 0, hashBytes, SaltSize, HashSize);

                // Return as Base64 string
                return Convert.ToBase64String(hashBytes);
            }
        }
    }
    
    /// <inheritdoc />
    public bool VerifyPassword(string password, string storedHash)
    {
        // Decode the stored hash
        byte[] hashBytes = Convert.FromBase64String(storedHash);

        // Extract the salt
        byte[] salt = new byte[SaltSize];
        Array.Copy(hashBytes, 0, salt, 0, SaltSize);

        // Compute the hash with the extracted salt
        using (var hmac = new HMACSHA512(salt))
        {
            byte[] computedHash = hmac.ComputeHash(Encoding.UTF8.GetBytes(password));

            // Compare the computed hash with the stored hash
            for (int i = 0; i < HashSize; i++)
            {
                if (hashBytes[SaltSize + i] != computedHash[i])
                {
                    return false;
                }
            }
            return true;
        }
    }
}