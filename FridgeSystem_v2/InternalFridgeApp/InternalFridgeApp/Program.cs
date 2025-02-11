using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Text.RegularExpressions;

namespace InternalFridgeApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Access config file path
            string binDirectory = Directory.GetCurrentDirectory();
            string projectDirectory = Directory.GetParent(Directory.GetParent(Directory.GetParent(Directory.GetParent(binDirectory).FullName).FullName).FullName).FullName;
            string configFilePath = Path.Combine(projectDirectory, "Config", "internal_config.txt");

            // Access database file path
            string dbBinDirectory = Directory.GetCurrentDirectory();
            string dbProjectDirectory = Directory.GetParent(Directory.GetParent(Directory.GetParent(Directory.GetParent(Directory.GetParent(dbBinDirectory).FullName).FullName).FullName).FullName).FullName;
            string dbFilePath = Path.Combine(dbProjectDirectory, "Data", "fridge-db.db");

            // Check if the config file exists
            if (!File.Exists(configFilePath))
            {
                // Call the method to configure the internal fridge
                ConfigureInternalFridge(configFilePath, dbFilePath);
            }

            // Check again if config file exists
            if (File.Exists(configFilePath))
            {
                // Read the chefID from the config file
                string chefID = File.ReadAllText(configFilePath).Trim();

                // Check if the chefID exists in the Chef table
                if (!ChefIDExists(chefID, dbFilePath))
                {
                    Console.WriteLine("The chefID in the config file does not exist in the Chef table.");
                    Console.WriteLine("Do you want to configure the internal fridge now or close the system?");
                    Console.WriteLine("1. Configure the internal fridge");
                    Console.WriteLine("2. Close the system");
                    string choice = Console.ReadLine().Trim();

                    if (choice == "1")
                    {
                        ConfigureInternalFridge(configFilePath, dbFilePath);
                        return;
                    }
                    else if (choice == "2")
                    {
                        Console.WriteLine("Closing system.");
                        return; // Exit the program
                    }
                    else
                    {
                        Console.WriteLine("Invalid choice. Closing system.");
                        return; // Exit the program
                    }
                }

                while (true)
                {
                    Console.WriteLine("Menu:");
                    Console.WriteLine("1. Insert or remove items in the fridge");
                    Console.WriteLine("2. Re-configure chef account linked to fridge");
                    Console.WriteLine("3. Close system");
                    Console.Write("Enter your choice: ");
                    string menuChoice = Console.ReadLine();

                    if (menuChoice == "1")
                    {
                        ManageFridgeItems(chefID, dbFilePath);
                    }
                    else if (menuChoice == "2")
                    {
                        ReconfigureChef(configFilePath, dbFilePath);
                    }
                    else if (menuChoice == "3")
                    {
                        Console.WriteLine("Closing system\n");
                        break; // Exit the inner while loop to log out
                    }
                    else
                    {
                        Console.WriteLine("Invalid choice. Please enter 1, 2, or 3.\n");
                    }
                }
            }
        }

        // Method to check if chefID exists in the Chef table
        static bool ChefIDExists(string chefID, string dbFilePath)
        {
            using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbFilePath};Version=3;"))
            {
                conn.Open();
                string query = "SELECT COUNT(*) FROM Chef WHERE chefID = @chefID";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@chefID", chefID);
                    int count = Convert.ToInt32(cmd.ExecuteScalar());
                    return count > 0;
                }
            }
        }


        // configure internal_fridge.txt file if it doesn't exist already
        static void ConfigureInternalFridge(string configFilePath, string dbFilePath)
        {
            // Ask user if they want to configure the internal fridge now
            Console.WriteLine("The internal configuration file does not exist or is invalid. Do you want to configure the internal door for the fridge now? (yes/no)");
            string response = Console.ReadLine().Trim().ToLower();

            if (response == "yes")
            {
                // Get chefID and password from user
                Console.WriteLine("Enter chefID:");
                string chefID = Console.ReadLine().Trim();

                Console.WriteLine("Enter password:");
                string password = Console.ReadLine().Trim();

                // Check credentials in the database
                using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbFilePath};Version=3;"))
                {
                    conn.Open();
                    string query = "SELECT COUNT(*) FROM Chef WHERE chefID = @chefID AND chefPass = @password";
                    using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                    {
                        cmd.Parameters.AddWithValue("@chefID", chefID);
                        cmd.Parameters.AddWithValue("@password", password);

                        int count = Convert.ToInt32(cmd.ExecuteScalar());

                        if (count > 0)
                        {
                            // Credentials are valid, create the file and write chefID to config file
                            File.WriteAllText(configFilePath, chefID);
                            Console.WriteLine("Internal door for the fridge configured successfully.");
                        }
                        else
                        {
                            Console.WriteLine("Invalid chefID or password. Configuration aborted.");
                        }
                    }
                }
            }
            else
            {
                Console.WriteLine("Program will now close.");
            }
        }

        // re configure the chef linked to the internal fridge if needed
        static void ReconfigureChef(string configFilePath, string dbFilePath)
        {
            // Read the stored chefID from the config file
            string storedChefID = File.ReadAllText(configFilePath).Trim();

            Console.WriteLine("To reconfigure, you must log in with the current chef credentials.");

            // Authenticate current chef
            Console.Write("Enter current chefID: ");
            string inputChefID = Console.ReadLine().Trim();

            Console.Write("Enter current password: ");
            string inputPassword = Console.ReadLine().Trim();

            using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbFilePath};Version=3;"))
            {
                conn.Open();
                string verifyQuery = "SELECT COUNT(*) FROM Chef WHERE chefID = @chefID AND chefPass = @password";
                using (SQLiteCommand verifyCmd = new SQLiteCommand(verifyQuery, conn))
                {
                    verifyCmd.Parameters.AddWithValue("@chefID", inputChefID);
                    verifyCmd.Parameters.AddWithValue("@password", inputPassword);

                    int verifyCount = Convert.ToInt32(verifyCmd.ExecuteScalar());

                    if (verifyCount == 0 || inputChefID != storedChefID)
                    {
                        Console.WriteLine("Invalid credentials. Reconfiguration aborted.");
                        return;
                    }
                }
            }

            Console.WriteLine("\nAuthentication successful. Proceeding with reconfiguration.");
            Console.WriteLine("Re-configure Chef Account for internal door:");
            Console.WriteLine("1. Proceed");
            Console.WriteLine("2. Return to previous menu");
            Console.Write("Enter your choice: ");
            string choice = Console.ReadLine().Trim();

            if (choice == "1")
            {
                Console.Write("Enter new chefID: ");
                string newChefID = Console.ReadLine().Trim();

                Console.Write("Enter new password: ");
                string newPassword = Console.ReadLine().Trim();

                using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbFilePath};Version=3;"))
                {
                    conn.Open();
                    string updateQuery = "SELECT COUNT(*) FROM Chef WHERE chefID = @chefID AND chefPass = @password";
                    using (SQLiteCommand updateCmd = new SQLiteCommand(updateQuery, conn))
                    {
                        updateCmd.Parameters.AddWithValue("@chefID", newChefID);
                        updateCmd.Parameters.AddWithValue("@password", newPassword);

                        int updateCount = Convert.ToInt32(updateCmd.ExecuteScalar());

                        if (updateCount > 0)
                        {
                            // Update config file with the new chefID
                            File.WriteAllText(configFilePath, newChefID);
                            Console.WriteLine("Chef account reconfigured successfully for the internal door of the fridge.");
                        }
                        else
                        {
                            Console.WriteLine("Invalid new chefID or password. Reconfiguration aborted.");
                        }
                    }
                }
            }
            else if (choice == "2")
            {
                Console.WriteLine("Returning to previous menu.");
            }
            else
            {
                Console.WriteLine("Invalid choice. Returning to previous menu.");
            }
        }

        // manage the insertion and removal of items in the internal side of the fridge as fast as possible once configured with the correct chef account
        static void ManageFridgeItems(string chefID, string dbFilePath)
        {
            using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbFilePath};Version=3;"))
            {
                conn.Open();

                // Display current items in the fridge for the chefID
                string query = "SELECT itemName, expirationDate, itemQuantity FROM FridgeItems WHERE chefID = @chefID";
                List<(string itemName, string expirationDate)> items = new List<(string itemName, string expirationDate)>();
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@chefID", chefID);
                    using (SQLiteDataReader reader = cmd.ExecuteReader())
                    {
                        Console.WriteLine("Current items in the fridge:");
                        int index = 1;
                        while (reader.Read())
                        {
                            Console.WriteLine($"{index}. Name: {reader["itemName"]}, Expiration Date: {reader["expirationDate"]}, Quantity: {reader["itemQuantity"]}");
                            items.Add((reader["itemName"].ToString(), reader["expirationDate"].ToString()));
                            index++;
                        }
                    }
                }

                bool continueManaging = true;
                while (continueManaging)
                {
                    Console.WriteLine("What would you like to do?");
                    Console.WriteLine("1. Insert an existing item");
                    Console.WriteLine("2. Insert a new item");
                    Console.WriteLine("3. Remove an item");
                    Console.WriteLine("4. Exit to previous menu");
                    string action = Console.ReadLine().Trim();

                    switch (action)
                    {
                        case "1":
                            InsertExistingItem(conn, chefID, items);
                            continueManaging = false;
                            break;
                        case "2":
                            InsertNewItem(conn, chefID);
                            continueManaging = false;
                            break;
                        case "3":
                            RemoveItem(conn, chefID, items);
                            CheckThresholds(conn, chefID);
                            continueManaging = false;
                            break;
                        case "4":
                            continueManaging = false;
                            Console.WriteLine("Exiting to the previous menu.");
                            break;
                        default:
                            Console.WriteLine("Invalid action. Please enter '1', '2', '3', or '4'.");
                            break;
                    }
                }
            }
        }

        // insert existing item
        static void InsertExistingItem(SQLiteConnection conn, string chefID, List<(string itemName, string expirationDate)> items)
        {
            int itemIndex;
            do
            {
                Console.WriteLine("Enter the number of the item you want to add more of:");
            } while (!int.TryParse(Console.ReadLine().Trim(), out itemIndex) || itemIndex < 1 || itemIndex > items.Count);

            int quantity;
            do
            {
                Console.WriteLine("Enter quantity:");
            } while (!IsValidQuantity(Console.ReadLine().Trim(), out quantity));

            var itemToAdd = items[itemIndex - 1];

            // Update the quantity of the existing item
            string query = "UPDATE FridgeItems SET itemQuantity = itemQuantity + @quantity WHERE chefID = @chefID AND itemName = @itemName AND expirationDate = @expirationDate";
            using (SQLiteCommand cmdUpdate = new SQLiteCommand(query, conn))
            {
                cmdUpdate.Parameters.AddWithValue("@quantity", quantity);
                cmdUpdate.Parameters.AddWithValue("@chefID", chefID);
                cmdUpdate.Parameters.AddWithValue("@itemName", itemToAdd.itemName);
                cmdUpdate.Parameters.AddWithValue("@expirationDate", itemToAdd.expirationDate);
                cmdUpdate.ExecuteNonQuery();
            }

            Console.WriteLine("Item quantity updated successfully.");
        }

        // insert an item not already in the fridge
        static void InsertNewItem(SQLiteConnection conn, string chefID)
        {
            string itemName;
            do
            {
                Console.WriteLine("Enter item name (letters only):");
                itemName = Console.ReadLine().Trim();
            } while (!IsValidItemName(itemName));

            string expirationDate;
            do
            {
                Console.WriteLine("Enter expiration date (yyyy-MM-dd):");
                expirationDate = Console.ReadLine().Trim();
            } while (!IsValidDate(expirationDate));

            int quantity;
            do
            {
                Console.WriteLine("Enter quantity:");
            } while (!IsValidQuantity(Console.ReadLine().Trim(), out quantity));

            // Check if the item already exists
            string query = "SELECT COUNT(*) FROM FridgeItems WHERE chefID = @chefID AND itemName = @itemName AND expirationDate = @expirationDate";
            using (SQLiteCommand cmdCheck = new SQLiteCommand(query, conn))
            {
                cmdCheck.Parameters.AddWithValue("@chefID", chefID);
                cmdCheck.Parameters.AddWithValue("@itemName", itemName);
                cmdCheck.Parameters.AddWithValue("@expirationDate", expirationDate);

                int count = Convert.ToInt32(cmdCheck.ExecuteScalar());

                if (count > 0)
                {
                    Console.WriteLine("This item with the same expiration date already exists. Please use the option to insert an existing item.");
                    return;
                }
            }

            // Insert a new item
            query = "INSERT INTO FridgeItems (chefID, itemName, expirationDate, itemQuantity, hasBeenAddedToHealthDocument, threshold) VALUES (@chefID, @itemName, @expirationDate, @quantity, 0, 1)";
            using (SQLiteCommand cmdInsert = new SQLiteCommand(query, conn))
            {
                cmdInsert.Parameters.AddWithValue("@chefID", chefID);
                cmdInsert.Parameters.AddWithValue("@itemName", itemName);
                cmdInsert.Parameters.AddWithValue("@expirationDate", expirationDate);
                cmdInsert.Parameters.AddWithValue("@quantity", quantity);
                cmdInsert.ExecuteNonQuery();
            }

            Console.WriteLine("New item inserted successfully.");
        }

        // remove item
        static void RemoveItem(SQLiteConnection conn, string chefID, List<(string itemName, string expirationDate)> items)
        {
            int itemIndex;
            do
            {
                Console.WriteLine("Enter the number of the item you want to remove:");
            } while (!int.TryParse(Console.ReadLine().Trim(), out itemIndex) || itemIndex < 1 || itemIndex > items.Count);

            int quantity;
            do
            {
                Console.WriteLine("Enter quantity:");
            } while (!IsValidQuantity(Console.ReadLine().Trim(), out quantity));

            var itemToRemove = items[itemIndex - 1];

            // Update the quantity of the existing item
            string query = "UPDATE FridgeItems SET itemQuantity = itemQuantity - @quantity WHERE chefID = @chefID AND itemName = @itemName AND expirationDate = @expirationDate";
            using (SQLiteCommand cmdUpdate = new SQLiteCommand(query, conn))
            {
                cmdUpdate.Parameters.AddWithValue("@quantity", quantity);
                cmdUpdate.Parameters.AddWithValue("@chefID", chefID);
                cmdUpdate.Parameters.AddWithValue("@itemName", itemToRemove.itemName);
                cmdUpdate.Parameters.AddWithValue("@expirationDate", itemToRemove.expirationDate);
                cmdUpdate.ExecuteNonQuery();
            }

            Console.WriteLine("Item quantity updated successfully.");
        }

        // check thresholds for items in the fridge and generate notification if needed
        static void CheckThresholds(SQLiteConnection conn, string chefID)
        {
            string query = "SELECT itemName, expirationDate, itemQuantity, threshold FROM FridgeItems WHERE chefID = @chefID";
            List<(string itemName, string expirationDate, int itemQuantity, int threshold)> items = new List<(string itemName, string expirationDate, int itemQuantity, int threshold)>();

            using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@chefID", chefID);
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string itemName = reader["itemName"].ToString();
                        string expirationDate = reader["expirationDate"].ToString();
                        int itemQuantity = Convert.ToInt32(reader["itemQuantity"]);
                        int threshold = Convert.ToInt32(reader["threshold"]);
                        items.Add((itemName, expirationDate, itemQuantity, threshold));
                    }
                }
            }

            foreach (var item in items)
            {
                if (item.itemQuantity < item.threshold)
                {
                    // Generate a notification
                    string notificationMessage = $"Threshold for: {item.itemName} with the expiration date: {item.expirationDate} is greater than the quantity of the item";
                    string insertQuery = "INSERT INTO Notifications (dateOfNotification, notificationMessage, chefID) VALUES (@dateOfNotification, @notificationMessage, @chefID)";
                    using (SQLiteCommand cmdInsert = new SQLiteCommand(insertQuery, conn))
                    {
                        cmdInsert.Parameters.AddWithValue("@dateOfNotification", DateTime.Now.ToString("yyyy-MM-dd"));
                        cmdInsert.Parameters.AddWithValue("@notificationMessage", notificationMessage);
                        cmdInsert.Parameters.AddWithValue("@chefID", chefID);
                        cmdInsert.ExecuteNonQuery();
                    }
                }
            }
        }

        // check date format yyyy-mm-dd
        static bool IsValidDate(string date)
        {
            return DateTime.TryParseExact(date, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out _);
        }

        // check if quantity input is a valid positive number
        static bool IsValidQuantity(string input, out int quantity)
        {
            return int.TryParse(input, out quantity) && quantity > 0;
        }

        // check item name if only letters
        static bool IsValidItemName(string itemName)
        {
            return Regex.IsMatch(itemName, @"^[a-zA-Z]+$");
        }



    }
}
