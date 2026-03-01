using System;
using InternManagementSystem.Data;
using InternManagementSystem.Models;
using InternManagementSystem.Utilities;

namespace InternManagementSystem.Services
{
    public class AuthService
    {
        private readonly UserRepository _userRepo = new UserRepository();

        public AuthResult Login(string username, string password)
        {
            if (string.IsNullOrWhiteSpace(username) || string.IsNullOrWhiteSpace(password))
                return AuthResult.Fail("Username and password are required.");

            User user;
            try
            {
                user = _userRepo.GetByUsername(username.Trim());
            }
            catch (Exception ex)
            {
                return AuthResult.Fail("Database connection failed: " + ex.Message);
            }

            if (user == null)
                return AuthResult.Fail("Invalid username or password.");

            // Retrieve salt from the query (we need a separate query that returns the salt)
            string salt;
            try
            {
                salt = GetSalt(username.Trim());
            }
            catch
            {
                return AuthResult.Fail("Authentication error. Please try again.");
            }

            if (!PasswordHelper.Verify(password, user.PasswordHash, salt))
                return AuthResult.Fail("Invalid username or password.");

            _userRepo.UpdateLastLogin(user.Id);
            _userRepo.LogActivity(user.Id, "Login", $"User '{user.Username}' signed in.");

            // For Candidate role, resolve the linked intern record
            int? linkedInternId = null;
            if (user.IsCandidate)
            {
                try
                {
                    using (var conn = DatabaseManager.Instance.GetConnection())
                    using (var cmd = new Npgsql.NpgsqlCommand(
                        "SELECT id FROM interns WHERE user_id = @uid LIMIT 1", conn))
                    {
                        cmd.Parameters.AddWithValue("@uid", user.Id);
                        var res = cmd.ExecuteScalar();
                        if (res != null && res != System.DBNull.Value)
                            linkedInternId = System.Convert.ToInt32(res);
                    }
                }
                catch { }
            }

            AppSession.Login(user, linkedInternId);
            return AuthResult.Ok(user);
        }

        private string GetSalt(string username)
        {
            using (var conn = DatabaseManager.Instance.GetConnection())
            using (var cmd  = new Npgsql.NpgsqlCommand(
                "SELECT password_salt FROM users WHERE username = @u AND is_active = TRUE", conn))
            {
                cmd.Parameters.AddWithValue("@u", username);
                var result = cmd.ExecuteScalar();
                return result?.ToString();
            }
        }

        public void Logout()
        {
            if (AppSession.IsLoggedIn)
                new UserRepository().LogActivity(AppSession.CurrentUser.Id, "Logout",
                    $"User '{AppSession.CurrentUser.Username}' signed out.");
            AppSession.Logout();
        }
    }

    public class AuthResult
    {
        public bool    Success { get; private set; }
        public string  Message { get; private set; }
        public User    User    { get; private set; }

        private AuthResult() { }

        public static AuthResult Ok(User user) =>
            new AuthResult { Success = true, User = user };

        public static AuthResult Fail(string message) =>
            new AuthResult { Success = false, Message = message };
    }
}
