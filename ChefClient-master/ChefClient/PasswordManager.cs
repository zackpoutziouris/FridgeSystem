using Konscious.Security.Cryptography;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;

namespace ChefClient
{
    internal class PasswordManager
    {
        public static byte[] GenerateSalt()
        {
            var rng = RandomNumberGenerator.Create();
            byte[] salt = new byte[16]; //Generate 16 byte salt

            //Generates salt value through rng
            rng.GetBytes(salt);
            return salt;
        }

        public static string HashPassword(string password)
        {

            var hasher = new Argon2id(Encoding.UTF8.GetBytes(password)); //Requires parameter as bytes[] format
            //Set constants for hash function
            hasher.Salt = GenerateSalt();
            hasher.DegreeOfParallelism = 4;
            hasher.MemorySize = 8192;
            hasher.Iterations = 4;

            byte[] hashBytes = hasher.GetBytes(32);//Generate hash
            return Convert.ToBase64String(hasher.Salt) + ":" + Convert.ToBase64String(hashBytes); //Convert to string in the format salt:hash
        }

        public static bool VerifyPassword(string inputPassword, string expectedPassword)
        {
            var expectedPasswordSplit = expectedPassword.Split(':'); //Split password into salt and hash
            var salt = Convert.FromBase64String(expectedPasswordSplit[0]);
            var storedHash = Convert.FromBase64String(expectedPasswordSplit[1]);

            using (var hasher = new Argon2id(Encoding.UTF8.GetBytes(inputPassword)))
            {
                //Hasher settings should match ones in registration
                hasher.Salt = salt;
                hasher.DegreeOfParallelism = 4;
                hasher.MemorySize = 8192;
                hasher.Iterations = 4;

                byte[] inputHash = hasher.GetBytes(32); // 32 bytes hash

                // Compare the hashes
                return inputHash.SequenceEqual(storedHash);
            }
        }
    }
}
