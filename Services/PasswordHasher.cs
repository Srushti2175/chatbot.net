using System;
using System.Security.Cryptography;
using System.Text;

namespace Final_project.Services
{
    public class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int HashSize = 20;
        private const int Iterations = 10000;

        public static (string hash, string salt) HashPassword(string password)
        {
            using (var rng = new RNGCryptoServiceProvider())
            {
                byte[] saltBytes = new byte[SaltSize];
                rng.GetBytes(saltBytes);

                using (var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, Iterations))
                {
                    byte[] hashBytes = pbkdf2.GetBytes(HashSize);

                    return (
                        Convert.ToBase64String(hashBytes),
                        Convert.ToBase64String(saltBytes)
                    );
                }
            }
        }

        public static bool VerifyPassword(string password, string hash, string salt)
        {
            try
            {
                byte[] saltBytes = Convert.FromBase64String(salt);
                using (var pbkdf2 = new Rfc2898DeriveBytes(password, saltBytes, Iterations))
                {
                    byte[] hashBytes = pbkdf2.GetBytes(HashSize);
                    string newHash = Convert.ToBase64String(hashBytes);
                    return newHash == hash;
                }
            }
            catch
            {
                return false;
            }
        }
    }
}
