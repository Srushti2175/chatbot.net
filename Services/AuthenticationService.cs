using System;
using Final_project.Models;

namespace Final_project.Services
{
    public class AuthenticationService
    {
        private readonly DatabaseHelper _dbHelper;

        public AuthenticationService()
        {
            _dbHelper = new DatabaseHelper();
        }

        public (bool success, string message, User user) Register(string email, string fullName, string password, string preferences = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                    return (false, "Email and password are required.", null);

                if (password.Length < 6)
                    return (false, "Password must be at least 6 characters long.", null);

                var existingUser = _dbHelper.GetUserByEmail(email);
                if (existingUser != null)
                    return (false, "Email already registered.", null);

                var (hash, salt) = PasswordHasher.HashPassword(password);

                var user = new User
                {
                    Email = email,
                    FullName = fullName ?? "Student",
                    PasswordHash = hash,
                    PasswordSalt = salt,
                    Preferences = preferences,
                    CreatedAt = DateTime.Now
                };

                bool inserted = _dbHelper.InsertUser(user);
                if (inserted)
                {
                    user = _dbHelper.GetUserByEmail(email);
                    return (true, "Registration successful!", user);
                }
                else
                {
                    return (false, "Failed to register user.", null);
                }
            }
            catch (Exception ex)
            {
                return (false, $"Registration error: {ex.Message}", null);
            }
        }

        public (bool success, string message, User user) Login(string email, string password)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(email) || string.IsNullOrWhiteSpace(password))
                    return (false, "Email and password are required.", null);

                var user = _dbHelper.GetUserByEmail(email);
                if (user == null)
                    return (false, "Invalid email or password.", null);

                if (!PasswordHasher.VerifyPassword(password, user.PasswordHash, user.PasswordSalt))
                    return (false, "Invalid email or password.", null);

                return (true, "Login successful!", user);
            }
            catch (Exception ex)
            {
                return (false, $"Login error: {ex.Message}", null);
            }
        }
    }
}
