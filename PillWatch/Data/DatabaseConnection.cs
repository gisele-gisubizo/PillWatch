using System;
using MySqlConnector;

namespace PillWatch.Data
{
    public static class DatabaseConnection
    {
        public static MySqlConnection GetConnection()
        {
            string connectionString =
                Environment.GetEnvironmentVariable(
                    "PILLWATCH_DB_CONNECTION"
                )
                ?? "Server=127.0.0.1;" +
                   "Port=3306;" +
                   "Database=pillwatch_db;" +
                   "User ID=root;" +
                   "Password=;";

            return new MySqlConnection(connectionString);
        }
    }
}