using System;
using System.Security.Cryptography;
using System.Text;

namespace InternManagementSystem.Utilities
{
    /// <summary>
    /// Provides PBKDF2-based password hashing and verification.
    /// Uses 100,000 iterations of HMAC-SHA512 with a 32-byte random salt.
    /// </summary>
    public static class PasswordHelper
    {
        private const int SaltBytes       = 32;
        private const int HashBytes        = 64;
        private const int Pbkdf2Iterations = 100_000;

        public static (string Hash, string Salt) HashPassword(string password)
        {
            byte[] saltBytes = new byte[SaltBytes];
            using (var rng = new RNGCryptoServiceProvider())
                rng.GetBytes(saltBytes);

            byte[] hashBytes = Pbkdf2(password, saltBytes, Pbkdf2Iterations, HashBytes);

            return (Convert.ToBase64String(hashBytes), Convert.ToBase64String(saltBytes));
        }

        public static bool Verify(string password, string storedHash, string storedSalt)
        {
            byte[] saltBytes = Convert.FromBase64String(storedSalt);
            byte[] hashBytes = Pbkdf2(password, saltBytes, Pbkdf2Iterations, HashBytes);
            return SlowEquals(Convert.FromBase64String(storedHash), hashBytes);
        }

        private static byte[] Pbkdf2(string password, byte[] salt, int iterations, int outputBytes)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA512))
                return pbkdf2.GetBytes(outputBytes);
        }

        /// <summary>Constant-time comparison to prevent timing attacks.</summary>
        private static bool SlowEquals(byte[] a, byte[] b)
        {
            uint diff = (uint)(a.Length ^ b.Length);
            for (int i = 0; i < a.Length && i < b.Length; i++)
                diff |= (uint)(a[i] ^ b[i]);
            return diff == 0;
        }
    }
}
