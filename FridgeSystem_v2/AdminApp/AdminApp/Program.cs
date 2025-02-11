using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Text.RegularExpressions;

namespace AdminApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Access database file
            string binDirectory = Directory.GetCurrentDirectory();
            string projectDirectory = Directory.GetParent(Directory.GetParent(Directory.GetParent(Directory.GetParent(Directory.GetParent(binDirectory).FullName).FullName).FullName).FullName).FullName;
            string dbFilePath = Path.Combine(projectDirectory, "Data", "fridge-db.db");

            // Build the connection string
            string connectionString = $"Data Source={dbFilePath};Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

                // Prompt user to choose to log in or close the program
                while (true)
                {
                    Console.WriteLine("Do you want to log in as an admin or close the program?");
                    Console.WriteLine("1. Log in as an admin");
                    Console.WriteLine("2. Close the program");
                    Console.Write("Enter your choice (1 or 2): ");
                    string choice = Console.ReadLine();

                    if (choice == "1")
                    {
                        Admin admin = AdminLogin(connection);
                        if (admin != null)
                        {
                            while (true)
                            {
                                Console.WriteLine("Menu:");
                                Console.WriteLine("1. Create a chef account");
                                Console.WriteLine("2. View all chef accounts");
                                Console.WriteLine("3. Change a chef password");
                                Console.WriteLine("4. Delete a chef account");
                                Console.WriteLine("5. View all driver accounts");
                                Console.WriteLine("6. Change a driver password");
                                Console.WriteLine("7. Delete a driver account");
                                Console.WriteLine("8. Create an admin account");
                                Console.WriteLine("9. View all admin accounts");
                                Console.WriteLine("10. Delete an admin account");
                                Console.WriteLine("11. Log out");
                                Console.Write("Enter your choice: ");
                                string menuChoice = Console.ReadLine();

                                if (menuChoice == "1")
                                {
                                    admin.CreateChefAccount(connection);
                                }
                                else if (menuChoice == "2")
                                {
                                    admin.ViewAllChefAccounts(connection);
                                }
                                else if (menuChoice == "3")
                                {
                                    admin.ChangeChefPassword(connection);
                                }
                                else if (menuChoice == "4")
                                {
                                    admin.DeleteChefAccount(connection);
                                }
                                else if (menuChoice == "5")
                                {
                                    admin.ViewAllDriverAccounts(connection);
                                }
                                else if (menuChoice == "6")
                                {
                                    admin.ChangeDriverPassword(connection);
                                }
                                else if (menuChoice == "7")
                                {
                                    admin.DeleteDriverAccount(connection);
                                }
                                else if (menuChoice == "8")
                                {
                                    admin.CreateAdminAccount(connection);
                                }
                                else if (menuChoice == "9")
                                {
                                    admin.ViewAdminAccounts(connection);
                                }
                                else if (menuChoice == "10")
                                {
                                    admin.DeleteAdminAccount(connection);
                                }
                                else if (menuChoice == "11")
                                {
                                    Console.WriteLine("Logging out...\n");
                                    break; // Exit the inner while loop to log out
                                }
                                else
                                {
                                    Console.WriteLine("Invalid choice. Please enter 1, 2, 3, 4, 5, 6, 7, or 8.\n");
                                }
                            }
                        }
                    }
                    else if (choice == "2")
                    {
                        Console.WriteLine("Program closed.");
                        return; // Exit the program
                    }
                    else
                    {
                        Console.WriteLine("Invalid choice. Please enter 1 or 2.\n");
                    }
                }
            }
        }

        // admin login fucntion
        static Admin AdminLogin(SQLiteConnection connection)
        {
            // Prompt user for username and password
            Console.Write("Enter admin ID: ");
            string inputUsername = Console.ReadLine();

            Console.Write("Enter password: ");
            string inputPassword = Console.ReadLine();

            // Query the database to find the admin with the entered username
            string query = "SELECT adminID, adminPass FROM Admin WHERE adminID = @username";
            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                command.Parameters.AddWithValue("@username", inputUsername);
                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        // Retrieve the stored password for the given username
                        string storedPassword = reader["adminPass"].ToString();
                        // Check credentials
                        if (storedPassword == inputPassword)
                        {
                            Console.WriteLine("Successfully logged in.\n");
                            return new Admin(inputUsername, storedPassword);
                        }
                        else
                        {
                            Console.WriteLine("Invalid password. Please try again.\n");
                            return null;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Admin ID not found. Please try again.\n");
                        return null;
                    }
                }
            }
        }
    }

    // admin class
    class Admin
    {
        public string AdminID { get; }
        public string AdminPass { get; }

        public Admin(string adminID, string adminPass)
        {
            AdminID = adminID;
            AdminPass = adminPass;
        }

        // admin create a chef account method
        public void CreateChefAccount(SQLiteConnection connection)
        {
            string chefID = null;
            string chefPassword = null;
            string restaurantAddress = null;

            while (true)
            {
                Console.Write("Enter new chef ID: ");
                chefID = Console.ReadLine();

                if (string.IsNullOrEmpty(chefID))
                {
                    Console.WriteLine("Chef ID cannot be null or empty. Please try again.");
                    continue;
                }

                // Check if chefID already exists
                string checkIDQuery = "SELECT COUNT(*) FROM Chef WHERE chefID = @chefID";
                using (SQLiteCommand checkIDCommand = new SQLiteCommand(checkIDQuery, connection))
                {
                    checkIDCommand.Parameters.AddWithValue("@chefID", chefID);
                    int count = Convert.ToInt32(checkIDCommand.ExecuteScalar());
                    if (count > 0)
                    {
                        Console.WriteLine("Chef ID already exists. Please enter a unique chef ID.");
                        chefID = null; // Reset chefID to continue the loop
                    }
                    else
                    {
                        break; // Exit the loop if chefID is unique
                    }
                }
            }

            while (string.IsNullOrEmpty(chefPassword))
            {
                Console.Write("Enter new chef password: ");
                chefPassword = Console.ReadLine();

                if (string.IsNullOrEmpty(chefPassword))
                {
                    Console.WriteLine("Chef password cannot be null or empty. Please try again.");
                }
            }

            while (string.IsNullOrEmpty(restaurantAddress) || !IsValidPostcode(restaurantAddress))
            {
                if (!string.IsNullOrEmpty(restaurantAddress) && !IsValidPostcode(restaurantAddress))
                {
                    Console.WriteLine("Please enter a valid restaurant address in the format: AA9A 9AA / A9A 9AA / A9 9AA / A99 9AA / AA9 9AA / AA99 9AA.");
                }

                Console.Write("Enter new restaurant address: ");
                restaurantAddress = Console.ReadLine();
            }

            Random random = new Random();
            int randomNumber = random.Next(10000000, 100000000);

            string query = "INSERT INTO Chef (chefID, chefPass, restaurantAddress, chefRearDoorOTP) VALUES (@chefID, @chefPass, @restaurantAddress, @chefRearDoorOTP)";
            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                command.Parameters.AddWithValue("@chefID", chefID);
                command.Parameters.AddWithValue("@chefPass", chefPassword);
                command.Parameters.AddWithValue("@restaurantAddress", restaurantAddress);
                command.Parameters.AddWithValue("@chefRearDoorOTP", randomNumber);

                try
                {
                    int result = command.ExecuteNonQuery();
                    if (result > 0)
                    {
                        Console.WriteLine("Chef account created successfully.\n");
                    }
                    else
                    {
                        Console.WriteLine("Failed to create chef account.\n");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error creating chef account: {ex.Message}\n");
                }
            }
        }

        // admin view all chef accounts method
        public void ViewAllChefAccounts(SQLiteConnection connection)
        {
            string query = "SELECT chefID, chefPass, restaurantAddress, chefRearDoorOTP FROM Chef";
            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    Console.WriteLine("Chef Accounts:");
                    Console.WriteLine("ID\t\tPassword\tRestaurant address\tRear Door OTP");
                    while (reader.Read())
                    {
                        string chefID = reader["chefID"].ToString();
                        string chefPass = reader["chefPass"].ToString();
                        string restaurantAddress = reader["restaurantAddress"].ToString();
                        string chefRearDoorOTP = reader["chefRearDoorOTP"].ToString();
                        Console.WriteLine($"{chefID}\t\t{chefPass}\t\t{restaurantAddress}\t\t\t{chefRearDoorOTP}");
                    }
                }
            }
        }

        // admin change chef password method
        public void ChangeChefPassword(SQLiteConnection connection)
        {
            Console.Write("Enter chef ID to change password: ");
            string chefID = Console.ReadLine();

            // Check if the chefID exists in the Chef table
            string queryCheck = "SELECT chefID FROM Chef WHERE chefID = @chefID";
            using (SQLiteCommand commandCheck = new SQLiteCommand(queryCheck, connection))
            {
                commandCheck.Parameters.AddWithValue("@chefID", chefID);
                using (SQLiteDataReader reader = commandCheck.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Console.Write("Enter new chef password: ");
                        string newChefPassword = Console.ReadLine();

                        if (string.IsNullOrEmpty(newChefPassword))
                        {
                            Console.WriteLine("Chef password cannot be null or empty. Please try again.");
                            return;
                        }

                        // Update the chef password in the database
                        string queryUpdate = "UPDATE Chef SET chefPass = @chefPass WHERE chefID = @chefID";
                        using (SQLiteCommand commandUpdate = new SQLiteCommand(queryUpdate, connection))
                        {
                            commandUpdate.Parameters.AddWithValue("@chefPass", newChefPassword);
                            commandUpdate.Parameters.AddWithValue("@chefID", chefID);

                            try
                            {
                                int result = commandUpdate.ExecuteNonQuery();
                                if (result > 0)
                                {
                                    Console.WriteLine("Chef password updated successfully.\n");
                                }
                                else
                                {
                                    Console.WriteLine("Failed to update chef password.\n");
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error updating chef password: {ex.Message}\n");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Chef ID not found.\n");
                    }
                }
            }
        }

        // admin delete chef account method
        public void DeleteChefAccount(SQLiteConnection connection)
        {
            Console.Write("Enter chef ID to delete: ");
            string chefID = Console.ReadLine();

            // Check if the chefID exists in the Chef table
            string queryCheck = "SELECT chefID FROM Chef WHERE chefID = @chefID";
            using (SQLiteCommand commandCheck = new SQLiteCommand(queryCheck, connection))
            {
                commandCheck.Parameters.AddWithValue("@chefID", chefID);
                using (SQLiteDataReader reader = commandCheck.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        // Chef ID exists, proceed to delete
                        string queryDelete = "DELETE FROM Chef WHERE chefID = @chefID";
                        using (SQLiteCommand commandDelete = new SQLiteCommand(queryDelete, connection))
                        {
                            commandDelete.Parameters.AddWithValue("@chefID", chefID);

                            try
                            {
                                int result = commandDelete.ExecuteNonQuery();
                                if (result > 0)
                                {
                                    Console.WriteLine("Chef account deleted successfully.\n");
                                }
                                else
                                {
                                    Console.WriteLine("Failed to delete chef account.\n");
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error deleting chef account: {ex.Message}\n");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Chef ID not found.\n");
                    }
                }
            }
        }

        // admin view all driver accounts method
        public void ViewAllDriverAccounts(SQLiteConnection connection)
        {
            string query = "SELECT driverID, driverPass, driverFullName FROM Driver";
            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    Console.WriteLine("Driver Accounts:");
                    Console.WriteLine("ID\t\tPassword\tFull name");
                    while (reader.Read())
                    {
                        string driverID = reader["driverID"].ToString();
                        string driverPass = reader["driverPass"].ToString();
                        string driverFullName = reader["driverFullName"].ToString();
                        Console.WriteLine($"{driverID}\t\t{driverPass}\t\t{driverFullName}");
                    }
                }
            }
        }

        // admin change driver password method
        public void ChangeDriverPassword(SQLiteConnection connection)
        {
            Console.Write("Enter driver ID to change password: ");
            string driverID = Console.ReadLine();

            // Check if the driverID exists in the Driver table
            string queryCheck = "SELECT driverID FROM Driver WHERE driverID = @driverID";
            using (SQLiteCommand commandCheck = new SQLiteCommand(queryCheck, connection))
            {
                commandCheck.Parameters.AddWithValue("@driverID", driverID);
                using (SQLiteDataReader reader = commandCheck.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        Console.Write("Enter new driver password: ");
                        string newDriverPassword = Console.ReadLine();

                        if (string.IsNullOrEmpty(newDriverPassword))
                        {
                            Console.WriteLine("Driver password cannot be null or empty. Please try again.");
                            return;
                        }

                        // Update the chef password in the database
                        string queryUpdate = "UPDATE Driver SET driverPass = @driverPass WHERE driverID = @driverID";
                        using (SQLiteCommand commandUpdate = new SQLiteCommand(queryUpdate, connection))
                        {
                            commandUpdate.Parameters.AddWithValue("@driverPass", newDriverPassword);
                            commandUpdate.Parameters.AddWithValue("@driverID", driverID);

                            try
                            {
                                int result = commandUpdate.ExecuteNonQuery();
                                if (result > 0)
                                {
                                    Console.WriteLine("Driver password updated successfully.\n");
                                }
                                else
                                {
                                    Console.WriteLine("Failed to update driver password.\n");
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error updating chef password: {ex.Message}\n");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("Driver ID not found.\n");
                    }
                }
            }
        }

        // admin delete driver account method
        public void DeleteDriverAccount(SQLiteConnection connection)
        {
            Console.Write("Enter driver ID to delete: ");
            string driverID = Console.ReadLine();

            // Check if the driverID exists in the Driver table
            string queryCheck = "SELECT driverID FROM Driver WHERE driverID = @driverID";
            using (SQLiteCommand commandCheck = new SQLiteCommand(queryCheck, connection))
            {
                commandCheck.Parameters.AddWithValue("@driverID", driverID);
                using (SQLiteDataReader reader = commandCheck.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        // driverID exists, proceed to delete
                        string queryDelete = "DELETE FROM Driver WHERE driverID = @driverID";
                        using (SQLiteCommand commandDelete = new SQLiteCommand(queryDelete, connection))
                        {
                            commandDelete.Parameters.AddWithValue("@driverID", driverID);

                            try
                            {
                                int result = commandDelete.ExecuteNonQuery();
                                if (result > 0)
                                {
                                    Console.WriteLine("Driver account deleted successfully.\n");
                                }
                                else
                                {
                                    Console.WriteLine("Failed to delete Driver account.\n");
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error deleting Driver account: {ex.Message}\n");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("driverID not found.\n");
                    }
                }
            }
        }

        // admin create admin account
        public void CreateAdminAccount(SQLiteConnection connection)
        {
            string adminID = null;
            string adminPassword = null;

            // Loop to get a valid adminID
            while (true)
            {
                Console.Write("Enter new admin ID: ");
                adminID = Console.ReadLine();

                if (string.IsNullOrEmpty(adminID))
                {
                    Console.WriteLine("Admin ID cannot be null or empty. Please try again.");
                    continue;
                }

                // Check if adminID already exists
                string checkIDQuery = "SELECT COUNT(*) FROM Admin WHERE adminID = @adminID";
                using (SQLiteCommand checkIDCommand = new SQLiteCommand(checkIDQuery, connection))
                {
                    checkIDCommand.Parameters.AddWithValue("@adminID", adminID);
                    int count = Convert.ToInt32(checkIDCommand.ExecuteScalar());
                    if (count > 0)
                    {
                        Console.WriteLine("Admin ID already exists. Please enter a unique admin ID.");
                        adminID = null; // Reset adminID to continue the loop
                    }
                    else
                    {
                        break; // Exit the loop if adminID is unique
                    }
                }
            }

            // Loop to get a valid adminPassword
            while (string.IsNullOrEmpty(adminPassword))
            {
                Console.Write("Enter new admin password: ");
                adminPassword = Console.ReadLine();

                if (string.IsNullOrEmpty(adminPassword))
                {
                    Console.WriteLine("Admin password cannot be null or empty. Please try again.");
                }
            }

            // Insert the new admin into the Admin table
            string query = "INSERT INTO Admin (adminID, adminPass) VALUES (@adminID, @adminPass)";
            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                command.Parameters.AddWithValue("@adminID", adminID);
                command.Parameters.AddWithValue("@adminPass", adminPassword);

                try
                {
                    int result = command.ExecuteNonQuery();
                    if (result > 0)
                    {
                        Console.WriteLine("Admin account created successfully.\n");
                    }
                    else
                    {
                        Console.WriteLine("Failed to create admin account.\n");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error creating admin account: {ex.Message}\n");
                }
            }
        }

        // admin view admin accounts
        public void ViewAdminAccounts(SQLiteConnection connection)
        {
            string query = "SELECT * FROM Admin";

            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                try
                {
                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        if (reader.HasRows)
                        {
                            Console.WriteLine("Admin Accounts:");
                            Console.WriteLine("---------------");

                            while (reader.Read())
                            {
                                string adminID = reader["adminID"].ToString();
                                string adminPass = reader["adminPass"].ToString();

                                Console.WriteLine($"Admin ID: {adminID}, Admin Password: {adminPass}");
                            }
                        }
                        else
                        {
                            Console.WriteLine("No admin accounts found.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error retrieving admin accounts: {ex.Message}");
                }
            }
        }

        // admin delete admin account
        public void DeleteAdminAccount(SQLiteConnection connection)
        {
            Console.Write("Enter admin ID to delete: ");
            string adminIDToDelete = Console.ReadLine();

            // Check if the entered adminID is the same as the logged-in admin's adminID
            if (adminIDToDelete == this.AdminID)
            {
                Console.WriteLine("Error: You cannot delete the account you are currently logged in with.\n");
                return;
            }

            // Check if the adminID exists in the Admin table
            string queryCheck = "SELECT adminID FROM Admin WHERE adminID = @adminID";
            using (SQLiteCommand commandCheck = new SQLiteCommand(queryCheck, connection))
            {
                commandCheck.Parameters.AddWithValue("@adminID", adminIDToDelete);
                using (SQLiteDataReader reader = commandCheck.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        // adminID exists, proceed to delete
                        string queryDelete = "DELETE FROM Admin WHERE adminID = @adminID";
                        using (SQLiteCommand commandDelete = new SQLiteCommand(queryDelete, connection))
                        {
                            commandDelete.Parameters.AddWithValue("@adminID", adminIDToDelete);

                            try
                            {
                                int result = commandDelete.ExecuteNonQuery();
                                if (result > 0)
                                {
                                    Console.WriteLine("Admin account deleted successfully.\n");
                                }
                                else
                                {
                                    Console.WriteLine("Failed to delete admin account.\n");
                                }
                            }
                            catch (Exception ex)
                            {
                                Console.WriteLine($"Error deleting admin account: {ex.Message}\n");
                            }
                        }
                    }
                    else
                    {
                        Console.WriteLine("adminID not found.\n");
                    }
                }
            }
        }

        // check the address to make sure its valid
        static bool IsValidPostcode(string address)
        {
            if (string.IsNullOrEmpty(address))
            {
                return false;
            }

            // Regex pattern for UK postcode formats
            string postcodePattern = @"^(?:[A-Z]{1,2}[0-9][A-Z0-9]?|[A-Z][0-9][A-Z]|[A-Z]{2}[0-9]{1,2}) [0-9][A-Z]{2}$";

            if (!Regex.IsMatch(address, postcodePattern))
            {
                return false;
            }

            return true;
        }



    }
}
