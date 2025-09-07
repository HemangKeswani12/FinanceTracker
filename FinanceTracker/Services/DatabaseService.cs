 using System;
using System.IO;
using Microsoft.Data.Sqlite;

namespace FinanceTracker.Services
{
    public class DatabaseService
    {
        private static DatabaseService _instance;
        private readonly string _connectionString;

        public static DatabaseService Instance
        {
            get
            {
                if (_instance == null)
                    _instance = new DatabaseService();
                return _instance;
            }
        }

        private DatabaseService()
        {
            var dbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), 
                "FinanceTracker", "finance.db");
            Directory.CreateDirectory(Path.GetDirectoryName(dbPath));
            _connectionString = $"Data Source={dbPath}";
        }

        public SqliteConnection GetConnection()
        {
            return new SqliteConnection(_connectionString);
        }

        public void InitializeDatabase()
        {
            using var connection = GetConnection();
            connection.Open();

            // Create Users table
            var createUsersTable = @"
                CREATE TABLE IF NOT EXISTS Users (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username TEXT NOT NULL UNIQUE,
                    PasswordHash TEXT NOT NULL,
                    Email TEXT,
                    Role TEXT,
                    CreatedDate TEXT,
                    LastLoginDate TEXT
                )";

            // Create Transactions table
            var createTransactionsTable = @"
                CREATE TABLE IF NOT EXISTS Transactions (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    UserId INTEGER NOT NULL,
                    Type TEXT NOT NULL,
                    Category TEXT NOT NULL,
                    Amount REAL NOT NULL,
                    Description TEXT,
                    Date TEXT NOT NULL,
                    Mood TEXT,
                    CreatedDate TEXT,
                    FOREIGN KEY (UserId) REFERENCES Users(Id)
                )";

            // Create Investments table
            var createInvestmentsTable = @"
                CREATE TABLE IF NOT EXISTS Investments (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    UserId INTEGER NOT NULL,
                    Name TEXT NOT NULL,
                    Symbol TEXT,
                    Type TEXT NOT NULL,
                    Sector TEXT,
                    PurchasePrice REAL NOT NULL,
                    CurrentPrice REAL NOT NULL,
                    Quantity INTEGER NOT NULL,
                    PurchaseDate TEXT NOT NULL,
                    FOREIGN KEY (UserId) REFERENCES Users(Id)
                )";

            // Create MarketData table
            var createMarketDataTable = @"
                CREATE TABLE IF NOT EXISTS MarketData (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Symbol TEXT NOT NULL,
                    Price REAL NOT NULL,
                    Change REAL,
                    ChangePercentage REAL,
                    UpdatedDate TEXT,
                    Sector TEXT,
                    NewsSentiment TEXT
                )";

            // Create Alerts table
            var createAlertsTable = @"
                CREATE TABLE IF NOT EXISTS Alerts (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    UserId INTEGER NOT NULL,
                    Type TEXT NOT NULL,
                    Title TEXT NOT NULL,
                    Message TEXT NOT NULL,
                    IsRead INTEGER NOT NULL,
                    CreatedDate TEXT,
                    FOREIGN KEY (UserId) REFERENCES Users(Id)
                )";

            // Create InflationData table
            var createInflationDataTable = @"
                CREATE TABLE IF NOT EXISTS InflationData (
                    Id INTEGER PRIMARY KEY AUTOINCREMENT,
                    Year INTEGER NOT NULL,
                    Month INTEGER NOT NULL,
                    Rate REAL NOT NULL,
                    RecordedDate TEXT
                )";

            using (var command = connection.CreateCommand())
            {
                command.CommandText = createUsersTable;
                command.ExecuteNonQuery();

                command.CommandText = createTransactionsTable;
                command.ExecuteNonQuery();

                command.CommandText = createInvestmentsTable;
                command.ExecuteNonQuery();

                command.CommandText = createMarketDataTable;
                command.ExecuteNonQuery();

                command.CommandText = createAlertsTable;
                command.ExecuteNonQuery();

                command.CommandText = createInflationDataTable;
                command.ExecuteNonQuery();
            }

            // Insert sample inflation data
            InsertSampleInflationData(connection);
        }

        private void InsertSampleInflationData(SqliteConnection connection)
        {
            var checkQuery = "SELECT COUNT(*) FROM InflationData";
            using var checkCommand = new SqliteCommand(checkQuery, connection);
            var count = Convert.ToInt32(checkCommand.ExecuteScalar());

            if (count == 0)
            {
                var insertQuery = @"
                    INSERT INTO InflationData (Year, Month, Rate, RecordedDate) VALUES
                    (2024, 1, 3.1, @date1),
                    (2024, 2, 3.2, @date2),
                    (2024, 3, 3.5, @date3),
                    (2024, 4, 3.4, @date4),
                    (2024, 5, 3.3, @date5),
                    (2024, 6, 3.0, @date6)";

                using var insertCommand = new SqliteCommand(insertQuery, connection);
                insertCommand.Parameters.AddWithValue("@date1", DateTime.Now.AddMonths(-5).ToString("O"));
                insertCommand.Parameters.AddWithValue("@date2", DateTime.Now.AddMonths(-4).ToString("O"));
                insertCommand.Parameters.AddWithValue("@date3", DateTime.Now.AddMonths(-3).ToString("O"));
                insertCommand.Parameters.AddWithValue("@date4", DateTime.Now.AddMonths(-2).ToString("O"));
                insertCommand.Parameters.AddWithValue("@date5", DateTime.Now.AddMonths(-1).ToString("O"));
                insertCommand.Parameters.AddWithValue("@date6", DateTime.Now.ToString("O"));
                insertCommand.ExecuteNonQuery();
            }
        }
    }
}