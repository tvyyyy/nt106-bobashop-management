using BobaShop.Application.Auth;

namespace BobaShop.Infrastructure.Auth;

public class PasswordHasher : IPasswordHasher
{
    public string Hash(string value) => BCrypt.Net.BCrypt.EnhancedHashPassword(value, workFactor: 11);

    public bool Verify(string value, string hash)
    {
        if (hash.StartsWith("$2", StringComparison.Ordinal)) return BCrypt.Net.BCrypt.EnhancedVerify(value, hash);
        var parts = hash.Split('$');
        if (parts.Length != 4 || parts[0] != "pbkdf2-sha256" || !int.TryParse(parts[1], out var iterations)) return false;
        try
        {
            var salt = Convert.FromBase64String(parts[2]);
            var expected = Convert.FromBase64String(parts[3]);
            var actual = System.Security.Cryptography.Rfc2898DeriveBytes.Pbkdf2(value, salt, iterations, System.Security.Cryptography.HashAlgorithmName.SHA256, expected.Length);
            return System.Security.Cryptography.CryptographicOperations.FixedTimeEquals(actual, expected);
        }
        catch (FormatException) { return false; }
    }
}
