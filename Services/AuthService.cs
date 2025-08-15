using System;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using thatsusuapp.Models;

namespace thatsusuapp.Services
{
    public class AuthService
    {
        private readonly DatabaseService _databaseService;

        public AuthService(DatabaseService databaseService)
        {
            _databaseService = databaseService;
        }

        public async Task<User> AuthenticateUserAsync(string username, string password)
        {
            var user = await _databaseService.GetUserByUsernameAsync(username);

            if (user != null && VerifyPassword(password, user.PasswordHash))
            {
                return user; // User is authenticated
            }

            return null; // Authentication failed
        }

        private bool VerifyPassword(string enteredPassword, string storedPasswordHash)
        {
            var hashedPassword = HashPassword(enteredPassword);
            return hashedPassword == storedPasswordHash;
        }

        private string HashPassword(string password)
        {
            // Use SHA256 hashing (consider using more secure methods like bcrypt in production)
            using (SHA256 sha256 = SHA256.Create())
            {
                byte[] hashedBytes = sha256.ComputeHash(Encoding.UTF8.GetBytes(password));
                return Convert.ToBase64String(hashedBytes);
            }
        }
    }
}
