 using System;
using System.Collections.Generic;
using System.Linq;
using FinanceTracker.Models;
using Microsoft.Data.Sqlite;

namespace FinanceTracker.Services
{
    public class TransactionService
    {
        private readonly DatabaseService _dbService;

        public TransactionService()
        {
            _dbService = DatabaseService.Instance;
        }

        public List<Transaction> GetUserTransactions(int userId)
        {
            var transactions = new List<Transaction>();

            using var connection = _dbService.GetConnection();
            connection.Open();

            var query = "SELECT * FROM Transactions WHERE UserId = @userId ORDER BY Date DESC";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@userId", userId);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                transactions.Add(ReadTransaction(reader));
            }

            return transactions;
        }

        public List<Transaction> GetTransactionsByMonth(int userId, int month, int year)
        {
            var transactions = new List<Transaction>();

            using var connection = _dbService.GetConnection();
            connection.Open();

            var query = @"
                SELECT * FROM Transactions 
                WHERE UserId = @userId 
                AND strftime('%m', Date) = @month 
                AND strftime('%Y', Date) = @year";

            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@userId", userId);
            command.Parameters.AddWithValue("@month", month.ToString("D2"));
            command.Parameters.AddWithValue("@year", year.ToString());

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                transactions.Add(ReadTransaction(reader));
            }

            return transactions;
        }

        public void AddTransaction(Transaction transaction)
        {
            using var connection = _dbService.GetConnection();
            connection.Open();

            var query = @"
                INSERT INTO Transactions (UserId, Type, Category, Amount, Description, Date, Mood, CreatedDate)
                VALUES (@userId, @type, @category, @amount, @description, @date, @mood, @createdDate)";

            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@userId", transaction.UserId);
            command.Parameters.AddWithValue("@type", transaction.Type.ToString());
            command.Parameters.AddWithValue("@category", transaction.Category.ToString());
            command.Parameters.AddWithValue("@amount", transaction.Amount);
            command.Parameters.AddWithValue("@description", transaction.Description ?? string.Empty);
            command.Parameters.AddWithValue("@date", transaction.Date.ToString("O"));
            command.Parameters.AddWithValue("@mood", transaction.Mood ?? string.Empty);
            command.Parameters.AddWithValue("@createdDate", transaction.CreatedDate.ToString("O"));

            command.ExecuteNonQuery();
        }

        public void UpdateTransaction(Transaction transaction)
        {
            using var connection = _dbService.GetConnection();
            connection.Open();

            var query = @"
                UPDATE Transactions 
                SET Type = @type, Category = @category, Amount = @amount, 
                    Description = @description, Date = @date, Mood = @mood
                WHERE Id = @id";

            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@type", transaction.Type.ToString());
            command.Parameters.AddWithValue("@category", transaction.Category.ToString());
            command.Parameters.AddWithValue("@amount", transaction.Amount);
            command.Parameters.AddWithValue("@description", transaction.Description ?? string.Empty);
            command.Parameters.AddWithValue("@date", transaction.Date.ToString("O"));
            command.Parameters.AddWithValue("@mood", transaction.Mood ?? string.Empty);
            command.Parameters.AddWithValue("@id", transaction.Id);

            command.ExecuteNonQuery();
        }

        public void DeleteTransaction(int id)
        {
            using var connection = _dbService.GetConnection();
            connection.Open();

            var query = "DELETE FROM Transactions WHERE Id = @id";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            command.ExecuteNonQuery();
        }

        private Transaction ReadTransaction(SqliteDataReader reader)
        {
            return new Transaction
            {
                Id = reader.GetInt32(0),
                UserId = reader.GetInt32(1),
                Type = Enum.Parse<TransactionType>(reader.GetString(2)),
                Category = Enum.Parse<TransactionCategory>(reader.GetString(3)),
                Amount = reader.GetDecimal(4),
                Description = reader.IsDBNull(5) ? null : reader.GetString(5),
                Date = DateTime.Parse(reader.GetString(6)),
                Mood = reader.IsDBNull(7) ? null : reader.GetString(7),
                CreatedDate = DateTime.Parse(reader.GetString(8))
            };
        }
    }
}