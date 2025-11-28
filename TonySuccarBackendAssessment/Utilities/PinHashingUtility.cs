using System.Security.Cryptography;
using System.Text;

namespace TonySuccarBackendAssessment.Utilities
{
    public static class PinHashingUtility
    {
        /// <summary>
        /// Hashes a PIN using PBKDF2 with SHA256
        /// </summary>
        public static string HashPin(string pin)
        {
            if (string.IsNullOrWhiteSpace(pin))
            {
                throw new ArgumentException("PIN cannot be null or empty.", nameof(pin));
            }

            // Generate a random salt (16 bytes)
            byte[] salt = new byte[16];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }

            // Hash the PIN using PBKDF2 with SHA256
            using (var pbkdf2 = new Rfc2898DeriveBytes(pin, salt, 10000, HashAlgorithmName.SHA256))
            {
                byte[] hash = pbkdf2.GetBytes(32);

                // Combine salt and hash for storage
                byte[] saltAndHash = new byte[salt.Length + hash.Length];
                Buffer.BlockCopy(salt, 0, saltAndHash, 0, salt.Length);
                Buffer.BlockCopy(hash, 0, saltAndHash, salt.Length, hash.Length);

                // Convert to Base64 for storage in database
                return Convert.ToBase64String(saltAndHash);
            }
        }

        /// <summary>
        /// Verifies a PIN against its hash
        /// </summary>
        public static bool VerifyPin(string pin, string pinHash)
        {
            if (string.IsNullOrWhiteSpace(pin) || string.IsNullOrWhiteSpace(pinHash))
            {
                return false;
            }

            try
            {
                // Decode the stored hash (salt + hash)
                byte[] saltAndHash = Convert.FromBase64String(pinHash);

                // Extract salt (first 16 bytes)
                byte[] salt = new byte[16];
                Buffer.BlockCopy(saltAndHash, 0, salt, 0, 16);

                // Extract stored hash (remaining bytes)
                byte[] storedHash = new byte[saltAndHash.Length - 16];
                Buffer.BlockCopy(saltAndHash, 16, storedHash, 0, storedHash.Length);

                // Hash the provided PIN with the same salt
                using (var pbkdf2 = new Rfc2898DeriveBytes(pin, salt, 10000, HashAlgorithmName.SHA256))
                {
                    byte[] computedHash = pbkdf2.GetBytes(32);

                    // Compare the hashes
                    return CompareBytesConstantTime(computedHash, storedHash);
                }
            }
            catch
            {
                return false;
            }
        }

        /// <summary>
        /// Constant-time comparison to prevent timing attacks
        /// </summary>
        private static bool CompareBytesConstantTime(byte[] a, byte[] b)
        {
            uint result = 0;
            for (int i = 0; i < a.Length && i < b.Length; i++)
            {
                result |= (uint)(a[i] ^ b[i]);
            }

            return result == 0 && a.Length == b.Length;
        }
    }
}
