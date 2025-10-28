using Microsoft.AspNetCore.Cryptography.KeyDerivation;
using System.Security.Cryptography;

namespace Quiz.Infrastructure.Persistence.Identity
{
    
    public static class PasswordHasher
    {
        public static string Hash(string password)
        {
           
            byte[] salt = RandomNumberGenerator.GetBytes(16);

            
            byte[] key = KeyDerivation.Pbkdf2(
                password: password,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 10000,
                numBytesRequested: 32);

          
            return $"{Convert.ToBase64String(salt)}:{Convert.ToBase64String(key)}";
        }
        public static bool Verify(string password, string stored)
        {
            var parts = stored.Split(':');
            if (parts.Length != 2) return false;

            byte[] salt = Convert.FromBase64String(parts[0]);
            byte[] storedKey = Convert.FromBase64String(parts[1]);

            byte[] derivedKey = KeyDerivation.Pbkdf2(
                password: password,
                salt: salt,
                prf: KeyDerivationPrf.HMACSHA256,
                iterationCount: 10000,
                numBytesRequested: 32);

           
            return CryptographicOperations.FixedTimeEquals(derivedKey, storedKey);
        }
    }
}
