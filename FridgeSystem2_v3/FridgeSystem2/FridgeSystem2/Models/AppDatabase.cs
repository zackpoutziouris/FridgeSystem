using SQLite;
using System;
using System.IO;

namespace FridgeSystem2.Models
{
    public static class AppDatabase
    {
        public static string DbPath { get; set; }
        public static string InternalConfigPath { get; set; }
        public static string RearConfigPath { get; set; }

        // Method to initialize and get a connection to the database
        public static SQLiteConnection GetDatabaseConnection()
        {
            if (string.IsNullOrEmpty(DbPath))
            {
                // Ensure the database path is set; if not, set it
                DbPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData), "fridge-db.db");
            }

            // Create or open the SQLite database connection
            var connection = new SQLiteConnection(DbPath);

            // Return the connection
            return connection;
        }
    }
}
