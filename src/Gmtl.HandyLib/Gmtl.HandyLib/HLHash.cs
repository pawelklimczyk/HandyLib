using System;
using System.Security.Cryptography;

namespace Gmtl.HandyLib
{
    public static class HLHash
    {
        private const int _saltSize = 32;
        private const int _iterations = 10000;
        private const int _keySize = 32;

        /// <summary>
        /// Computes has for given input
        /// The computed hash is different each time because the salt is generated dynamically
        /// </summary>
        /// <param name="input">input to hash</param>
        public static string ComputeHash(string input)
        {
            byte[] salt = GenerateSalt();

            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(input, salt, _iterations))
            {
                byte[] hash = pbkdf2.GetBytes(_keySize);
                return Convert.ToBase64String(salt) + ":" + Convert.ToBase64String(hash);
            }
        }


        public static bool ValidateHash(string inpuHash, string input)
        {
            if (string.IsNullOrEmpty(inpuHash) || input == null)
            {
                return false;
            }

            string[] parts = inpuHash.Split(':');
            if (parts.Length != 2)
            {
                return false;
            }

            byte[] salt;
            byte[] hashToCheck;
            try
            {
                salt = Convert.FromBase64String(parts[0]);
                hashToCheck = Convert.FromBase64String(parts[1]);
            }
            catch (FormatException)
            {
                return false;
            }

            // Rfc2898DeriveBytes rejects salts shorter than 8 bytes; such a hash cannot be ours.
            if (salt.Length < 8 || hashToCheck.Length != _keySize)
            {
                return false;
            }

            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(input, salt, _iterations))
            {
                byte[] computedHash = pbkdf2.GetBytes(_keySize);
                return CompareByteArrays(hashToCheck, computedHash);
            }
        }

        /// <remarks>Use a salt of at least 8 bytes: .NET Framework and .NET Core 3.1 throw <see cref="ArgumentException"/> for shorter salts, .NET 6+ accept them.</remarks>
        public static string ComputeHashWithSalt(string input, byte[] salt)
        {
            byte[] hash = ComputeHashWithSaltBytes(input, salt);

            return Convert.ToBase64String(hash);
        }

        private static byte[] ComputeHashWithSaltBytes(string input, byte[] salt)
        {
            using (Rfc2898DeriveBytes pbkdf2 = new Rfc2898DeriveBytes(input, salt, _iterations))
            {
                return pbkdf2.GetBytes(_keySize);
            }
        }

        private static byte[] GenerateSalt()
        {
            byte[] salt = new byte[_saltSize];
            using (RandomNumberGenerator rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            return salt;
        }

        private static bool CompareByteArrays(byte[] array1, byte[] array2)
        {
            if (array1.Length != array2.Length)
            {
                return false;
            }

            // Constant-time comparison: always inspect every byte so timing does not leak the mismatch position.
            int diff = 0;
            for (int i = 0; i < array1.Length; i++)
            {
                diff |= array1[i] ^ array2[i];
            }
            return diff == 0;
        }
    }
}
