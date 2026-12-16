using System.Security.Cryptography;

namespace FinalProject.Services;

public interface IPasswordHasher
{
    string Hash(string password);
    bool Verify(string password, string storedHash);
}

// Milestones 03-05 used one SHA-256 hash with no salt. That is fast to crack:
// the same password always gives the same hash, and a GPU can try billions per second.
//
// The final version uses PBKDF2:
// - a random SALT for every user, so equal passwords get different hashes;
// - 210 000 ITERATIONS of HMAC-SHA512, so every guess is slow (OWASP recommendation);
// - a constant-time comparison, so the time of the check reveals nothing.
//
// Stored format: "iterations.salt.hash" (salt and hash in Base64).
public class Pbkdf2PasswordHasher : IPasswordHasher
{
    private const int SaltSize = 16;     // 128 bits
    private const int HashSize = 32;     // 256 bits
    private const int Iterations = 210_000;
    private static readonly HashAlgorithmName Algorithm = HashAlgorithmName.SHA512;

    public string Hash(string password)
    {
        byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);
        byte[] hash = Rfc2898DeriveBytes.Pbkdf2(password, salt, Iterations, Algorithm, HashSize);

        return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
    }

    public bool Verify(string password, string storedHash)
    {
        string[] parts = storedHash.Split('.');
        if (parts.Length != 3 || !int.TryParse(parts[0], out int iterations))
        {
            return false;
        }

        byte[] salt = Convert.FromBase64String(parts[1]);
        byte[] expected = Convert.FromBase64String(parts[2]);
        byte[] actual = Rfc2898DeriveBytes.Pbkdf2(password, salt, iterations, Algorithm, expected.Length);

        return CryptographicOperations.FixedTimeEquals(actual, expected);
    }
}
