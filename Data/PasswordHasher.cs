using System.Security.Cryptography;
using System.Text;

namespace RestaurantlyMvc.Data
{
    // Simple salted SHA-256 hasher. Good enough for this demo project;
    // for production use ASP.NET Core Identity's PasswordHasher<T> instead.
    public static class PasswordHasher
    {
        public static string GenerateSalt()
        {
            var bytes = RandomNumberGenerator.GetBytes(16);
            return Convert.ToBase64String(bytes);
        }

        public static string Hash(string password, string salt)
        {
            using var sha256 = SHA256.Create();
            var combined = Encoding.UTF8.GetBytes(salt + password);
            var hash = sha256.ComputeHash(combined);
            return Convert.ToBase64String(hash);
        }

        public static bool Verify(string password, string salt, string expectedHash)
        {
            var actual = Hash(password, salt);
            return actual == expectedHash;
        }
    }
}
