 using System;
using System.Collections.Generic;
using FinanceTracker.Models;
using Microsoft.Data.Sqlite;

namespace FinanceTracker.Services
{
    public class InvestmentService
    {
        private readonly DatabaseService _dbService;

        public InvestmentService()
        {
            _dbService = DatabaseService.Instance;
        }

        public List<Investment> GetUserInvestments(int userId)
        {
            var investments = new List<Investment>();

            using var connection = _dbService.GetConnection();
            connection.Open();

            var query = "SELECT * FROM Investments WHERE UserId = @userId";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@userId", userId);

            using var reader = command.ExecuteReader();
            while (reader.Read())
            {
                investments.Add(ReadInvestment(reader));
            }

            return investments;
        }

        public void AddInvestment(Investment investment)
        {
            using var connection = _dbService.GetConnection();
            connection.Open();

            var query = @"
                INSERT INTO Investments (UserId, Name, Symbol, Type, Sector, PurchasePrice, CurrentPrice, Quantity, PurchaseDate)
                VALUES (@userId, @name, @symbol, @type, @sector, @purchasePrice, @currentPrice, @quantity, @purchaseDate)";

            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@userId", investment.UserId);
            command.Parameters.AddWithValue("@name", investment.Name);
            command.Parameters.AddWithValue("@symbol", investment.Symbol ?? string.Empty);
            command.Parameters.AddWithValue("@type", investment.Type.ToString());
            command.Parameters.AddWithValue("@sector", investment.Sector ?? string.Empty);
            command.Parameters.AddWithValue("@purchasePrice", investment.PurchasePrice);
            command.Parameters.AddWithValue("@currentPrice", investment.CurrentPrice);
            command.Parameters.AddWithValue("@quantity", investment.Quantity);
            command.Parameters.AddWithValue("@purchaseDate", investment.PurchaseDate.ToString("O"));

            command.ExecuteNonQuery();
        }

        public void UpdateInvestment(Investment investment)
        {
            using var connection = _dbService.GetConnection();
            connection.Open();

            var query = @"
                UPDATE Investments 
                SET Name = @name, Symbol = @symbol, Type = @type, Sector = @sector, 
                    PurchasePrice = @purchasePrice, CurrentPrice = @currentPrice, 
                    Quantity = @quantity, PurchaseDate = @purchaseDate
                WHERE Id = @id";

            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@name", investment.Name);
            command.Parameters.AddWithValue("@symbol", investment.Symbol ?? string.Empty);
            command.Parameters.AddWithValue("@type", investment.Type.ToString());
            command.Parameters.AddWithValue("@sector", investment.Sector ?? string.Empty);
            command.Parameters.AddWithValue("@purchasePrice", investment.PurchasePrice);
            command.Parameters.AddWithValue("@currentPrice", investment.CurrentPrice);
            command.Parameters.AddWithValue("@quantity", investment.Quantity);
            command.Parameters.AddWithValue("@purchaseDate", investment.PurchaseDate.ToString("O"));
            command.Parameters.AddWithValue("@id", investment.Id);

            command.ExecuteNonQuery();
        }

        public void DeleteInvestment(int id)
        {
            using var connection = _dbService.GetConnection();
            connection.Open();

            var query = "DELETE FROM Investments WHERE Id = @id";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@id", id);

            command.ExecuteNonQuery();
        }

        public void UpdateInvestmentPrice(int id, decimal newPrice)
        {
            using var connection = _dbService.GetConnection();
            connection.Open();

            var query = "UPDATE Investments SET CurrentPrice = @price WHERE Id = @id";
            using var command = new SqliteCommand(query, connection);
            command.Parameters.AddWithValue("@price", newPrice);
            command.Parameters.AddWithValue("@id", id);

            command.ExecuteNonQuery();
        }

        private Investment ReadInvestment(SqliteDataReader reader)
        {
            return new Investment
            {
                Id = reader.GetInt32(0),
                UserId = reader.GetInt32(1),
                Name = reader.GetString(2),
                Symbol = reader.IsDBNull(3) ? null : reader.GetString(3),
                Type = Enum.Parse<InvestmentType>(reader.GetString(4)),
                Sector = reader.IsDBNull(5) ? null : reader.GetString(5),
                PurchasePrice = reader.GetDecimal(6),
                CurrentPrice = reader.GetDecimal(7),
                Quantity = reader.GetInt32(8),
                PurchaseDate = DateTime.Parse(reader.GetString(9))
            };
        }
    }
}