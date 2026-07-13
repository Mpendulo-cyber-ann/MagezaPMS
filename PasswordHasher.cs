using System;
using System.Security.Cryptography;
using System.Text;

namespace MagezaPMS.DAL
{
    /// <summary>
    /// Simple, dependency-free SHA-256 password hashing.
    /// For production hardening, swap this for BCrypt.Net-Next (adds salt + work factor).
    /// </summary>
    public static class PasswordHasher
    {
        public static string Hash(string plainText)
        {
            using (var sha256 = SHA256.Create())
            {
                var bytes = Encoding.UTF8.GetBytes(plainText);
                var hash = sha256.ComputeHash(bytes);
                var sb = new StringBuilder();
                foreach (var b in hash)
                    sb.Append(b.ToString("x2"));
                return sb.ToString();
            }
        }

        public static bool Verify(string plainText, string storedHash)
        {
            return string.Equals(Hash(plainText), storedHash, StringComparison.OrdinalIgnoreCase);
        }
    }
}
