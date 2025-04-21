using BAL.Interfaces;

using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BAL.Reps
{
    public class PasswordHashService : IPasswordHashService
    {
        public string HashPassword(string password)
        {
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(password); //Here, the BCrypt.Net.BCrypt.HashPassword method is used to hash the password.
            return passwordHash;
        }

        public bool VerifyPassword(string hashedPassword, string providedPassword)
        {
            var isVerified = BCrypt.Net.BCrypt.Verify(providedPassword, hashedPassword);
            return isVerified;
        }
    }
}
