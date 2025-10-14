using System;
using System.Security.Cryptography;

namespace Core.Helpers
{
    /// <summary>
    /// Hash y verificación de contraseñas con PBKDF2 (SHA-256).
    /// Formato almacenado: {iteraciones}.{saltBase64}.{hashBase64}
    /// </summary>
    public static class PasswordHelper
    {
        private const int SaltSize = 16;       // 128 bits
        private const int KeySize = 32;       // 256 bits
        private const int Iterations = 100_000;

        public static string HashPassword(string plain)
        {
            if (string.IsNullOrWhiteSpace(plain))
                throw new ArgumentException("La contraseña no puede estar vacía.");

            byte[] salt = new byte[SaltSize];
            RandomNumberGenerator.Fill(salt);

            var hash = PBKDF2(plain, salt, Iterations, KeySize);
            return $"{Iterations}.{Convert.ToBase64String(salt)}.{Convert.ToBase64String(hash)}";
        }

        public static bool VerifyPassword(string plain, string stored)
        {
            if (string.IsNullOrWhiteSpace(plain) || string.IsNullOrWhiteSpace(stored))
                return false;

            var parts = stored.Split('.', 3);
            if (parts.Length != 3) return false;
            if (!int.TryParse(parts[0], out int iters)) return false;

            var salt = Convert.FromBase64String(parts[1]);
            var expected = Convert.FromBase64String(parts[2]);
            var actual = PBKDF2(plain, salt, iters, expected.Length);

            return CryptographicOperations.FixedTimeEquals(actual, expected);
        }

        private static byte[] PBKDF2(string plain, byte[] salt, int iterations, int keySize)
        {
            using var pbkdf2 = new Rfc2898DeriveBytes(plain, salt, iterations, HashAlgorithmName.SHA256);
            return pbkdf2.GetBytes(keySize);
        }
    }
}
