using System;
using System.Security.Cryptography;

namespace SmartCampus.Services
{
    public static class PasswordService
    {
        private const int Iterations = 600000;

        // Hacher le mot de passe
        public static string HashPassword(string password)
        {
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                32
            );

            return Convert.ToBase64String(salt) + ":" +
                   Convert.ToBase64String(hash);
        }

        // Vérifier le mot de passe
        public static bool VerifyPassword(
            string password, string storedHash)
        {
            if (string.IsNullOrWhiteSpace(storedHash))
                return false;

            string[] parts = storedHash.Split(':');

            if (parts.Length != 2)
                return false;

            try
            {
                byte[] salt = Convert.FromBase64String(parts[0]);

                byte[] originalHash =
                    Convert.FromBase64String(parts[1]);

                if (salt.Length != 16 || originalHash.Length != 32)
                    return false;

                byte[] newHash = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    Iterations,
                    HashAlgorithmName.SHA256,
                    32
                );

                return CryptographicOperations.FixedTimeEquals(
                    originalHash, newHash);
            }
            catch (FormatException)
            {
                return false;
            }
        }
    }
}