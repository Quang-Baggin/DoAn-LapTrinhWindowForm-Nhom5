using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;

namespace DoAn_LapTrinhWindowForm.BLL.Security
{
    public static class PasswordHelper
    {
        private const int Iterations = 600000;
        private const int SaltSize = 16;
        private const int HashSize = 32;

        // Băm mật khẩu
        public static string HashPassword(string password)
        {
            if (string.IsNullOrWhiteSpace(password))
                throw new ArgumentException("Mật khẩu không được để trống.");

            byte[] salt = RandomNumberGenerator.GetBytes(SaltSize);

            byte[] hash = Rfc2898DeriveBytes.Pbkdf2(
                password,
                salt,
                Iterations,
                HashAlgorithmName.SHA256,
                HashSize
            );

            return $"pbkdf2-sha256${Iterations}$" +
                   $"{Convert.ToBase64String(salt)}$" +
                   $"{Convert.ToBase64String(hash)}";
        }

        // Kiểm tra mật khẩu
        public static bool VerifyPassword(
            string password,
            string passwordHash)
        {
            try
            {
                if (string.IsNullOrEmpty(password) ||
                    string.IsNullOrEmpty(passwordHash))
                    return false;

                string[] parts = passwordHash.Split('$');

                if (parts.Length != 4 ||
                    parts[0] != "pbkdf2-sha256")
                    return false;

                if (!int.TryParse(parts[1], out int iterations) ||
                    iterations < 1 || iterations > 2000000)
                    return false;

                byte[] salt = Convert.FromBase64String(parts[2]);
                byte[] expectedHash = Convert.FromBase64String(parts[3]);

                if (salt.Length != SaltSize ||
                    expectedHash.Length != HashSize)
                    return false;

                byte[] actualHash = Rfc2898DeriveBytes.Pbkdf2(
                    password,
                    salt,
                    iterations,
                    HashAlgorithmName.SHA256,
                    HashSize
                );

                return CryptographicOperations.FixedTimeEquals(
                    actualHash,
                    expectedHash
                );
            }
            catch
            {
                return false;
            }
        }
    }
}
