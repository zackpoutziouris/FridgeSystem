using System;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace FridgeApp
{
    class Program
    {
        static void Main(string[] args)
        {
            string binDirectory = Directory.GetCurrentDirectory(); // bin\Debug\net8.0

            // Navigate up three levels to get the project root
            string projectDirectory = Directory.GetParent(Directory.GetParent(Directory.GetParent(Directory.GetParent(binDirectory).FullName).FullName).FullName).FullName;

            // Combine the project directory with the "Data" folder and the "fridge-db.db" file
            string dbFilePath = Path.Combine(projectDirectory, "Data", "fridge-db.db");

            // Build the connection string
            string connectionString = $"Data Source={dbFilePath};Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                connection.Open();
                string query = "SELECT username, password FROM Chef LIMIT 1"; // Adjusted query to get the first row only

                using (SQLiteCommand command = new SQLiteCommand(query, connection))
                {
                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            // Retrieve username and password from the first row
                            string storedUsername = reader["username"].ToString();
                            string storedPassword = reader["password"].ToString();

                            // Prompt user to choose to log in or close the program
                            while (true)
                            {
                                Console.WriteLine("Do you want to log in as a chef or close the program?");
                                Console.WriteLine("1. Log in as a chef");
                                Console.WriteLine("2. Close the program");
                                Console.Write("Enter your choice (1 or 2): ");
                                string choice = Console.ReadLine();

                                if (choice == "1")
                                {
                                    // Prompt user for username and password
                                    Console.Write("Enter username: ");
                                    string inputUsername = Console.ReadLine();

                                    Console.Write("Enter password: ");
                                    string inputPassword = Console.ReadLine();

                                    // Check credentials
                                    if (storedUsername == inputUsername && storedPassword == inputPassword)
                                    {
                                        Console.WriteLine("Successfully logged in.\n");
                                        while (true)
                                        {
                                            Console.WriteLine("Menu:");
                                            Console.WriteLine("1. View rear door pass code");
                                            Console.WriteLine("2. Change password");
                                            Console.WriteLine("3. Log out");
                                            Console.Write("Enter your choice: ");
                                            string menuChoice = Console.ReadLine();

                                            if (menuChoice == "1")
                                            {
                                                // Display the rear door pass code (assuming it's stored in the same table)
                                                string passCodeQuery = "SELECT rearDoorKey FROM Chef LIMIT 1";
                                                using (SQLiteCommand passCodeCommand = new SQLiteCommand(passCodeQuery, connection))
                                                {
                                                    using (SQLiteDataReader passCodeReader = passCodeCommand.ExecuteReader())
                                                    {
                                                        if (passCodeReader.Read())
                                                        {
                                                            string passCode = passCodeReader["rearDoorKey"].ToString();
                                                            Console.WriteLine("Rear door pass code: " + passCode + "\n");
                                                        }
                                                    }
                                                }
                                            }
                                            else if (menuChoice == "2")
                                            {
                                                // Change password
                                                Console.Write("Enter new password: ");
                                                string newPassword = Console.ReadLine();

                                                string updateQuery = "UPDATE Chef SET password = @password WHERE username = @username";
                                                using (SQLiteCommand updateCommand = new SQLiteCommand(updateQuery, connection))
                                                {
                                                    updateCommand.Parameters.AddWithValue("@password", newPassword);
                                                    updateCommand.Parameters.AddWithValue("@username", storedUsername);
                                                    updateCommand.ExecuteNonQuery();
                                                    storedPassword = newPassword; // Update the stored password
                                                    Console.WriteLine("Password successfully changed.\n");
                                                }
                                            }
                                            else if (menuChoice == "3")
                                            {
                                                Console.WriteLine("Logging out...\n");
                                                break; // Exit the inner while loop to log out
                                            }
                                            else
                                            {
                                                Console.WriteLine("Invalid choice. Please enter 1, 2, or 3.\n");
                                            }
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("Invalid username or password.\n");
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
                        else
                        {
                            Console.WriteLine("No data found in the table.");
                        }
                    }
                }
            }
        }
    }
}