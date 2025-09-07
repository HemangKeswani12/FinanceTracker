 using System;
using System.Linq;
using BCrypt.Net;
using FinanceTracker.Models;
using Microsoft.Data.Sqlite;

namespace FinanceTracker.Services
{
    public class AuthenticationService
    {
        private static AuthenticationService _instance;
        private readonly DatabaseService _dbService;

        public User CurrentUser { get; private set; }

        public static AuthenticationService Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new AuthenticationService();
                return _instance;
            }
        }

        private AuthenticationService()
        {
            _dbService = DatabaseService.Instance;
        }

        public bool Login(string username, string password)
        {
            using var connection = _dbService.GetConnection();
            connection.Open();

            var query = "SELECT * FROM Users WHERE Username = @username";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@username", username);

            using var reader = command.ExecuteReader();
            if (reader.Read())
            {
                var user = new User
                {
                    Id = reader.GetInt32(0),
                    Username = reader.GetString(1),
                    PasswordHash = reader.GetString(2),
                    Email = reader.IsDBNull(3) ? null : reader.GetString(3),
                    Role = reader.IsDBNull(4) ? "User" : reader.GetString(4)
                };

                if (BCrypt.Net.BCrypt.Verify(password, user.PasswordHash))
                {
                    CurrentUser = user;
                    UpdateLastLoginDate(user.Id);
                    return true;
                }
            }

            return false;
        }

        public bool Register(string username, string password, string email = null)
        {
            using var connection = _dbService.GetConnection();
            connection.Open();

            // Check if username exists
            var checkQuery = "SELECT COUNT(*) FROM Users WHERE Username = @username";
            using var checkCommand = new SqliteCommand(checkQuery, connection);
            checkCommand.Parameters.AddWithValue("@username", username);
            
            var count = Convert.ToInt32(checkCommand.ExecuteScalar());
            if (count > 0)
                return false;

            // Insert new user
            var passwordHash = BCrypt.Net.BCrypt.HashPassword(password);
            var insertQuery = @"
                INSERT INTO Users (Username, PasswordHash, Email, Role, CreatedDate) 
                VALUES (@username, @passwordHash, @email, @role, @createdDate)";

            using var insertCommand = new SqliteCommand(insertQuery, connection);
            insertCommand.Parameters.AddWithValue("@username", username);
            insertCommand.Parameters.AddWithValue("@passwordHash", passwordHash);
            insertCommand.Parameters.AddWithValue("@email", email ?? string.Empty);
            insertCommand.Parameters.AddWithValue("@role", "User");
            insertCommand.Parameters.AddWithValue("@createdDate", DateTime.Now.ToString("O"));

            insertCommand.ExecuteNonQuery();
            return true;
        }

        public void Logout()
        {
            CurrentUser = null;
        }

        private void UpdateLastLoginDate(int userId)
        {
            using var connection = _dbService.GetConnection();
            connection.Open();

            var query = "UPDATE Users SET LastLoginDate = @date WHERE Id = @id";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@date", DateTime.Now.ToString("O"));
            command.Parameters.AddWithValue("@id", userId);
            command.ExecuteNonQuery();
        }
    }
}