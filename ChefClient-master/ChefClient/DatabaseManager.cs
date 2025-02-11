using Microsoft.Maui.ApplicationModel.Communication;
using SQLite;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace ChefClient
{
    internal class DatabaseManager
    {
        private static SQLiteAsyncConnection connection;

        public static async Task InitializeDatabaseAsync()
        {
            // Get the path to the database in the device's file system
            string dbPath = Path.Combine(FileSystem.AppDataDirectory, "AppDatabase.db");

            // Initialize SQLiteAsyncConnection with the database path
            connection = new SQLiteAsyncConnection(dbPath);

            // Ensure the User table is created if it doesn't already exist
            await connection.CreateTableAsync<User>();
        }

        public static async Task<int> SaveUser(User user)
        {
            return await connection.InsertAsync(user);
        }

        public static async Task<User> RetrieveUser(string username)
        {
            return await connection.Table<User>().FirstOrDefaultAsync(user => user.Username == username);

        }
    }
}
