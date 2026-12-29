using System;
using System.Globalization;
using System.Security.Cryptography;

namespace HomeworkTracker
{
    internal static class PasswordService
    {
        private const int Iterations = 600000;
        private const int SaltSize = 16;
        private const int HashSize = 32;
        private const string Algorithm = "pbkdf2-sha256";

        // Turns a password into a salted PBKDF2 hash that is safe to store.
        public static string Hash(string password)
        {
            var salt = new byte[SaltSize];
            using (var random = RandomNumberGenerator.Create())
                random.GetBytes(salt);

            byte[] hash = Derive(password, salt, Iterations);
            return Algorithm + "$" + Iterations.ToString(CultureInfo.InvariantCulture)
                + "$" + Convert.ToBase64String(salt) + "$" + Convert.ToBase64String(hash);
        }

        // Checks if a password matches a stored hash.
        public static bool Verify(string password, string encodedHash)
        {
            if (password == null || string.IsNullOrEmpty(encodedHash)) return false;
            try
            {
                string[] parts = encodedHash.Split('$');
                int iterations;
                if (parts.Length != 4 || parts[0] != Algorithm ||
                    !int.TryParse(parts[1], NumberStyles.None, CultureInfo.InvariantCulture, out iterations)
                    || iterations < 100000 || iterations > 2000000)
                    return false;

                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expected = Convert.FromBase64String(parts[3]);
                if (salt.Length != SaltSize || expected.Length != HashSize) return false;

                byte[] actual = Derive(password, salt, iterations);
                int difference = 0;
                for (int index = 0; index < expected.Length; index++)
                    difference |= expected[index] ^ actual[index];
                return difference == 0;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        // Calculates the PBKDF2-SHA256 hash bytes from a password and a salt.
        private static byte[] Derive(string password, byte[] salt, int iterations)
        {
            using (var derivation = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
                return derivation.GetBytes(HashSize);
        }
    }
}
