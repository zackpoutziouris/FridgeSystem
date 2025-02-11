using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.IO;
using System.Security.Cryptography;
using System.Text.RegularExpressions;

namespace RearFridgeApp
{
    class Program
    {
        static void Main(string[] args)
        {
            // Access config file path
            string binDirectory = Directory.GetCurrentDirectory();
            string projectDirectory = Directory.GetParent(Directory.GetParent(Directory.GetParent(Directory.GetParent(binDirectory).FullName).FullName).FullName).FullName;
            string configFilePath = Path.Combine(projectDirectory, "Config", "rear_config.txt");

            // Access database file path
            string dbBinDirectory = Directory.GetCurrentDirectory();
            string dbProjectDirectory = Directory.GetParent(Directory.GetParent(Directory.GetParent(Directory.GetParent(Directory.GetParent(dbBinDirectory).FullName).FullName).FullName).FullName).FullName;
            string dbFilePath = Path.Combine(dbProjectDirectory, "Data", "fridge-db.db");

            // Check if the config file exists
            if (!File.Exists(configFilePath))
            {
                // Call the method to configure the rear fridge
                ConfigureRearFridge(configFilePath, dbFilePath);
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
                    Console.WriteLine("Do you want to configure the rear fridge now or close the system?");
                    Console.WriteLine("1. Configure the rear fridge");
                    Console.WriteLine("2. Close the system");
                    string choice = Console.ReadLine().Trim();

                    if (choice == "1")
                    {
                        ConfigureRearFridge(configFilePath, dbFilePath);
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
                    Console.WriteLine("1. Open rear door");
                    Console.WriteLine("2. Re-configure chef account linked to fridge");
                    Console.WriteLine("3. Close system");
                    Console.Write("Enter your choice: ");
                    string menuChoice = Console.ReadLine();

                    if (menuChoice == "1")
                    {
                        OpenRearDoor(chefID, dbFilePath);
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

        // configure rear_fridge.txt file if it doesn't exist already
        static void ConfigureRearFridge(string configFilePath, string dbFilePath)
        {
            // Ask user if they want to configure the rear fridge now
            Console.WriteLine("The rear configuration file does not exist. Do you want to configure the rear door for the fridge now? (yes/no)");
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
                            Console.WriteLine("Rear door for the fridge configured successfully.");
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

        // re configure the chef linked to the rear fridge if needed
        static void ReconfigureChef(string configFilePath, string dbFilePath)
        {
            // Read current chefID from the config file
            string currentChefID = File.ReadAllText(configFilePath).Trim();

            Console.WriteLine("To reconfigure, please log in with the current chef credentials.");
            Console.Write("Enter current chefID: ");
            string inputChefID = Console.ReadLine().Trim();

            Console.Write("Enter current password: ");
            string inputPassword = Console.ReadLine().Trim();

            // Verify current credentials
            using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbFilePath};Version=3;"))
            {
                conn.Open();
                string verifyQuery = "SELECT COUNT(*) FROM Chef WHERE chefID = @chefID AND chefPass = @password";
                using (SQLiteCommand verifyCmd = new SQLiteCommand(verifyQuery, conn))
                {
                    verifyCmd.Parameters.AddWithValue("@chefID", inputChefID);
                    verifyCmd.Parameters.AddWithValue("@password", inputPassword);

                    int verifyCount = Convert.ToInt32(verifyCmd.ExecuteScalar());

                    if (verifyCount == 0 || inputChefID != currentChefID)
                    {
                        Console.WriteLine("Invalid credentials. Reconfiguration aborted.");
                        return;
                    }
                }
            }

            // Proceed with reconfiguration
            Console.WriteLine("\nAuthentication successful. Proceeding with reconfiguration.");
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
                        Console.WriteLine("Chef account reconfigured successfully.");
                    }
                    else
                    {
                        Console.WriteLine("Invalid new chefID or password. Reconfiguration aborted.");
                    }
                }
            }
        }

        // Open rear door
        static void OpenRearDoor(string chefID, string dbFilePath)
        {
            Console.WriteLine("Enter One Time Password:");
            string otp = Console.ReadLine().Trim();

            using (SQLiteConnection conn = new SQLiteConnection($"Data Source={dbFilePath};Version=3;"))
            {
                conn.Open();
                string query = "SELECT chefRearDoorOTP FROM Chef WHERE chefID = @chefID";
                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@chefID", chefID);
                    string storedOtp = cmd.ExecuteScalar()?.ToString();

                    if (storedOtp == otp)
                    {
                        // OTP is correct, generate a new one
                        string newOtp = GenerateRandomNumber(8);
                        string updateQuery = "UPDATE Chef SET chefRearDoorOTP = @newOtp WHERE chefID = @chefID";
                        using (SQLiteCommand updateCmd = new SQLiteCommand(updateQuery, conn))
                        {
                            updateCmd.Parameters.AddWithValue("@newOtp", newOtp);
                            updateCmd.Parameters.AddWithValue("@chefID", chefID);
                            updateCmd.ExecuteNonQuery();
                        }

                        while (true)
                        {
                            Console.WriteLine("What do you want to do:");
                            Console.WriteLine("1. Insert items");
                            Console.WriteLine("2. Close the rear door");
                            Console.Write("Enter your choice: ");
                            string action = Console.ReadLine().Trim();

                            if (action == "1")
                            {
                                InsertItemsAndValidateDelivery(chefID, conn);
                            }
                            else if (action == "2")
                            {
                                Console.WriteLine("Closing the rear door and returning to previous menu.");
                                break;
                            }
                            else
                            {
                                Console.WriteLine("Invalid choice. Please enter 1 or 2.");
                            }
                        }
                    }
                    else
                    {
                        // OTP is incorrect, generate a new one
                        string newOtp = GenerateRandomNumber(8);
                        string updateQuery = "UPDATE Chef SET chefRearDoorOTP = @newOtp WHERE chefID = @chefID";
                        using (SQLiteCommand updateCmd = new SQLiteCommand(updateQuery, conn))
                        {
                            updateCmd.Parameters.AddWithValue("@newOtp", newOtp);
                            updateCmd.Parameters.AddWithValue("@chefID", chefID);
                            updateCmd.ExecuteNonQuery();
                        }

                        Console.WriteLine("Invalid OTP. A new OTP has been generated. Returning to previous menu.");
                    }
                }
            }
        }

        // insert items and validate the delivery to the active buy order they are delivering
        static void InsertItemsAndValidateDelivery(string chefID, SQLiteConnection conn)
        {
            string enteredOrderID = GetValidOrderID(chefID, conn);
            if (enteredOrderID == null) return;

            bool hasMoreItems = true;
            Dictionary<string, int> deliveredItems = new Dictionary<string, int>();

            while (hasMoreItems)
            {
                GetItemDetails(out string itemName, out int itemQuantity, out DateTime expirationDate);
                InsertOrUpdateItem(chefID, itemName, itemQuantity, expirationDate, conn);

                // Track delivered items
                if (deliveredItems.ContainsKey(itemName))
                {
                    deliveredItems[itemName] += itemQuantity;
                }
                else
                {
                    deliveredItems[itemName] = itemQuantity;
                }

                hasMoreItems = AskIfMoreItems();
            }

            bool deliverySuccess = ValidateDelivery(chefID, enteredOrderID, deliveredItems, conn);
            InsertNotification(deliverySuccess, enteredOrderID, chefID, conn);
            CompleteOrderProcessing(enteredOrderID, chefID, deliveredItems, conn);
        }

        static string GetValidOrderID(string chefID, SQLiteConnection conn)
        {
            string enteredOrderID = "";
            bool validOrder = false;

            while (!validOrder)
            {
                Console.WriteLine("Please enter the Active Buy Order ID you are delivering:");
                enteredOrderID = Console.ReadLine();

                string query = "SELECT COUNT(*) FROM ActiveBuyOrders WHERE ActiveBuyOrderID = @ActiveBuyOrderID AND ChefID = @ChefID";

                using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
                {
                    cmd.Parameters.AddWithValue("@ActiveBuyOrderID", enteredOrderID);
                    cmd.Parameters.AddWithValue("@ChefID", chefID);

                    int count = Convert.ToInt32(cmd.ExecuteScalar());

                    if (count > 0)
                    {
                        Console.WriteLine("Order ID is valid. Proceeding with delivery.");
                        validOrder = true;
                    }
                    else
                    {
                        Console.WriteLine("The Active Buy Order ID does not match. Would you like to try again? (Press 1 for retry, 2 to exit)");
                        string choice = Console.ReadLine();

                        if (choice == "2")
                        {
                            Console.WriteLine("Exiting...");
                            return null;
                        }
                        else if (choice != "1")
                        {
                            Console.WriteLine("Invalid option. Exiting...");
                            return null;
                        }
                    }
                }
            }
            return enteredOrderID;
        }

        static void GetItemDetails(out string itemName, out int itemQuantity, out DateTime expirationDate)
        {
            // Validate item name
            do
            {
                Console.Write("Enter item name: ");
                itemName = Console.ReadLine();
            } while (!IsValidItemName(itemName));

            // Validate item quantity
            do
            {
                Console.Write("Enter item quantity: ");
            } while (!IsValidQuantity(Console.ReadLine(), out itemQuantity));

            // Validate expiration date
            string expirationDateString;
            do
            {
                Console.Write("Enter expiration date (YYYY-MM-DD): ");
                expirationDateString = Console.ReadLine();
            } while (!IsValidDate(expirationDateString));

            expirationDate = DateTime.ParseExact(expirationDateString, "yyyy-MM-dd", null);
        }

        static void InsertOrUpdateItem(string chefID, string itemName, int itemQuantity, DateTime expirationDate, SQLiteConnection conn)
        {
            string checkItemQuery = @"
        SELECT itemQuantity 
        FROM FridgeItems 
        WHERE itemName = @itemName 
        AND expirationDate = @expirationDate 
        AND chefID = @chefID";

            int existingQuantity = 0;
            using (SQLiteCommand checkItemCmd = new SQLiteCommand(checkItemQuery, conn))
            {
                checkItemCmd.Parameters.AddWithValue("@itemName", itemName);
                checkItemCmd.Parameters.AddWithValue("@expirationDate", expirationDate.ToString("yyyy-MM-dd"));
                checkItemCmd.Parameters.AddWithValue("@chefID", chefID);

                object result = checkItemCmd.ExecuteScalar();
                if (result != null)
                {
                    existingQuantity = Convert.ToInt32(result);
                }
            }

            if (existingQuantity > 0)
            {
                // Update the quantity if the item exists
                Console.WriteLine($"Item {itemName} with expiration date {expirationDate.ToString("yyyy-MM-dd")} already exists. Updating quantity...");
                string updateQuery = @"
            UPDATE FridgeItems
            SET itemQuantity = itemQuantity + @itemQuantity
            WHERE itemName = @itemName 
            AND expirationDate = @expirationDate 
            AND chefID = @chefID";

                using (SQLiteCommand updateCmd = new SQLiteCommand(updateQuery, conn))
                {
                    updateCmd.Parameters.AddWithValue("@itemName", itemName);
                    updateCmd.Parameters.AddWithValue("@expirationDate", expirationDate.ToString("yyyy-MM-dd"));
                    updateCmd.Parameters.AddWithValue("@chefID", chefID);
                    updateCmd.Parameters.AddWithValue("@itemQuantity", itemQuantity);
                    updateCmd.ExecuteNonQuery();
                }
            }
            else
            {
                // Insert new item
                string insertFridgeItemQuery = @"
            INSERT INTO FridgeItems (itemName, expirationDate, chefID, itemQuantity, hasBeenAddedToHealthDocument, threshold)
            VALUES (@itemName, @expirationDate, @chefID, @itemQuantity, 0, 0)";

                using (SQLiteCommand insertFridgeItemCmd = new SQLiteCommand(insertFridgeItemQuery, conn))
                {
                    insertFridgeItemCmd.Parameters.AddWithValue("@itemName", itemName);
                    insertFridgeItemCmd.Parameters.AddWithValue("@expirationDate", expirationDate.ToString("yyyy-MM-dd"));
                    insertFridgeItemCmd.Parameters.AddWithValue("@chefID", chefID);
                    insertFridgeItemCmd.Parameters.AddWithValue("@itemQuantity", itemQuantity);
                    insertFridgeItemCmd.ExecuteNonQuery();
                }
            }
        }

        static bool AskIfMoreItems()
        {
            bool validResponse = false;
            while (!validResponse)
            {
                Console.Write("Do you have another item to deliver? (yes/no): ");
                string moreItemsResponse = Console.ReadLine().ToLower();

                if (moreItemsResponse == "yes")
                {
                    validResponse = true;
                    return true;
                }
                else if (moreItemsResponse == "no")
                {
                    validResponse = true;
                    return false;
                }
                else
                {
                    Console.WriteLine("Invalid response. Please enter 'yes' or 'no'.");
                }
            }
            return false;
        }

        static bool ValidateDelivery(string chefID, string enteredOrderID, Dictionary<string, int> deliveredItems, SQLiteConnection conn)
        {
            bool deliverySuccess = true;
            string checkActiveOrderItemsQuery = @"
        SELECT itemName, itemQuantity 
        FROM ActiveOrderItems 
        WHERE ActiveBuyOrderID = @ActiveBuyOrderID";

            using (SQLiteCommand checkActiveOrderItemsCmd = new SQLiteCommand(checkActiveOrderItemsQuery, conn))
            {
                checkActiveOrderItemsCmd.Parameters.AddWithValue("@ActiveBuyOrderID", enteredOrderID);
                using (SQLiteDataReader reader = checkActiveOrderItemsCmd.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string dbItemName = reader["itemName"].ToString();
                        int dbItemQuantity = Convert.ToInt32(reader["itemQuantity"]);

                        if (deliveredItems.ContainsKey(dbItemName))
                        {
                            if (deliveredItems[dbItemName] != dbItemQuantity)
                            {
                                deliverySuccess = false;
                            }
                        }
                        else
                        {
                            deliverySuccess = false;
                        }
                    }
                }
            }
            return deliverySuccess;
        }

        static void InsertNotification(bool deliverySuccess, string enteredOrderID, string chefID, SQLiteConnection conn)
        {
            string notificationMessage = deliverySuccess
                ? $"Buy order with ID {enteredOrderID} delivered correctly"
                : $"Buy order with ID {enteredOrderID} delivered incorrectly";

            string insertNotificationQuery = @"
        INSERT INTO Notifications (dateOfNotification, notificationMessage, chefID)
        VALUES (@dateOfNotification, @notificationMessage, @chefID)";

            using (SQLiteCommand insertNotificationCmd = new SQLiteCommand(insertNotificationQuery, conn))
            {
                insertNotificationCmd.Parameters.AddWithValue("@dateOfNotification", DateTime.Now.ToString("yyyy-MM-dd"));
                insertNotificationCmd.Parameters.AddWithValue("@notificationMessage", notificationMessage);
                insertNotificationCmd.Parameters.AddWithValue("@chefID", chefID);
                insertNotificationCmd.ExecuteNonQuery();
            }
        }

        static void CompleteOrderProcessing(string enteredOrderID, string chefID, Dictionary<string, int> deliveredItems, SQLiteConnection conn)
        {
            // After inserting the notification, insert into CompletedBuyOrders, CompletedOrderItems, and delete from ActiveBuyOrders
            string getOrderDetailsQuery = @"
    SELECT orderDate, supplierName, restaurantAddress 
    FROM ActiveBuyOrders 
    WHERE ActiveBuyOrderID = @ActiveBuyOrderID";

            using (SQLiteCommand getOrderDetailsCmd = new SQLiteCommand(getOrderDetailsQuery, conn))
            {
                getOrderDetailsCmd.Parameters.AddWithValue("@ActiveBuyOrderID", enteredOrderID);
                using (SQLiteDataReader reader = getOrderDetailsCmd.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        // Fetch orderDate as TEXT
                        string orderDate = reader["orderDate"].ToString();  // orderDate is TEXT in this case
                        string supplierName = reader["supplierName"].ToString();
                        string restaurantAddress = reader["restaurantAddress"].ToString();

                        // Insert into CompletedBuyOrders
                        string insertCompletedOrderQuery = @"
                INSERT INTO CompletedBuyOrders (completedBuyOrderID, chefID, orderDate, supplierName, restaurantAddress)
                VALUES (@completedBuyOrderID, @chefID, @orderDate, @supplierName, @restaurantAddress)";

                        using (SQLiteCommand insertCompletedOrderCmd = new SQLiteCommand(insertCompletedOrderQuery, conn))
                        {
                            insertCompletedOrderCmd.Parameters.AddWithValue("@completedBuyOrderID", enteredOrderID);
                            insertCompletedOrderCmd.Parameters.AddWithValue("@chefID", chefID);
                            insertCompletedOrderCmd.Parameters.AddWithValue("@orderDate", orderDate);
                            insertCompletedOrderCmd.Parameters.AddWithValue("@supplierName", supplierName);
                            insertCompletedOrderCmd.Parameters.AddWithValue("@restaurantAddress", restaurantAddress);
                            insertCompletedOrderCmd.ExecuteNonQuery();
                        }

                        // Retrieve all items from ActiveOrderItems for the given enteredOrderID
                        string getActiveOrderItemsQuery = @"
                SELECT itemName, itemQuantity 
                FROM ActiveOrderItems 
                WHERE ActiveBuyOrderID = @ActiveBuyOrderID";

                        using (SQLiteCommand getActiveOrderItemsCmd = new SQLiteCommand(getActiveOrderItemsQuery, conn))
                        {
                            getActiveOrderItemsCmd.Parameters.AddWithValue("@ActiveBuyOrderID", enteredOrderID);
                            using (SQLiteDataReader activeOrderItemsReader = getActiveOrderItemsCmd.ExecuteReader())
                            {
                                // Track delivered items that already exist in ActiveOrderItems
                                HashSet<string> processedItems = new HashSet<string>();

                                while (activeOrderItemsReader.Read())
                                {
                                    string itemName = activeOrderItemsReader["itemName"].ToString();
                                    int itemQuantity = Convert.ToInt32(activeOrderItemsReader["itemQuantity"]);

                                    // Get the delivered quantity from the deliveredItems dictionary (if available)
                                    int deliveredQuantity = deliveredItems.ContainsKey(itemName) ? deliveredItems[itemName] : 0;

                                    // Insert into CompletedOrderItems, now including quantityDelivered
                                    string insertCompletedOrderItemsQuery = @"
                            INSERT INTO CompletedOrderItems (completedBuyOrderID, itemName, itemQuantity, quantityDelivered)
                            VALUES (@completedBuyOrderID, @itemName, @itemQuantity, @quantityDelivered)";

                                    using (SQLiteCommand insertCompletedOrderItemsCmd = new SQLiteCommand(insertCompletedOrderItemsQuery, conn))
                                    {
                                        insertCompletedOrderItemsCmd.Parameters.AddWithValue("@completedBuyOrderID", enteredOrderID);
                                        insertCompletedOrderItemsCmd.Parameters.AddWithValue("@itemName", itemName);
                                        insertCompletedOrderItemsCmd.Parameters.AddWithValue("@itemQuantity", itemQuantity);
                                        insertCompletedOrderItemsCmd.Parameters.AddWithValue("@quantityDelivered", deliveredQuantity);
                                        insertCompletedOrderItemsCmd.ExecuteNonQuery();
                                    }

                                    // Mark this item as processed
                                    processedItems.Add(itemName);
                                }

                                // Now insert extra items from the deliveredItems dictionary
                                foreach (var deliveredItem in deliveredItems)
                                {
                                    string itemName = deliveredItem.Key;
                                    int deliveredQuantity = deliveredItem.Value;

                                    // Only insert if the item was not processed from ActiveOrderItems
                                    if (!processedItems.Contains(itemName))
                                    {
                                        string insertExtraCompletedOrderItemQuery = @"
                                INSERT INTO CompletedOrderItems (completedBuyOrderID, itemName, itemQuantity, quantityDelivered)
                                VALUES (@completedBuyOrderID, @itemName, 0, @quantityDelivered)"; // itemQuantity is 0 for new items

                                        using (SQLiteCommand insertExtraCompletedOrderItemCmd = new SQLiteCommand(insertExtraCompletedOrderItemQuery, conn))
                                        {
                                            insertExtraCompletedOrderItemCmd.Parameters.AddWithValue("@completedBuyOrderID", enteredOrderID);
                                            insertExtraCompletedOrderItemCmd.Parameters.AddWithValue("@itemName", itemName);
                                            insertExtraCompletedOrderItemCmd.Parameters.AddWithValue("@quantityDelivered", deliveredQuantity);
                                            insertExtraCompletedOrderItemCmd.ExecuteNonQuery();
                                        }
                                    }
                                }
                            }
                        }

                        // Delete from ActiveOrderItems for the given enteredOrderID
                        string deleteActiveOrderItemsQuery = "DELETE FROM ActiveOrderItems WHERE ActiveBuyOrderID = @ActiveBuyOrderID";
                        using (SQLiteCommand deleteActiveOrderItemsCmd = new SQLiteCommand(deleteActiveOrderItemsQuery, conn))
                        {
                            deleteActiveOrderItemsCmd.Parameters.AddWithValue("@ActiveBuyOrderID", enteredOrderID);
                            deleteActiveOrderItemsCmd.ExecuteNonQuery();
                        }

                        // Delete from ActiveBuyOrders
                        string deleteActiveOrderQuery = "DELETE FROM ActiveBuyOrders WHERE ActiveBuyOrderID = @ActiveBuyOrderID";
                        using (SQLiteCommand deleteActiveOrderCmd = new SQLiteCommand(deleteActiveOrderQuery, conn))
                        {
                            deleteActiveOrderCmd.Parameters.AddWithValue("@ActiveBuyOrderID", enteredOrderID);
                            deleteActiveOrderCmd.ExecuteNonQuery();
                        }
                    }
                }
            }
        }


        // Generate an 8-digit random number
        static string GenerateRandomNumber(int length)
        {
            using (RNGCryptoServiceProvider rng = new RNGCryptoServiceProvider())
            {
                byte[] data = new byte[length];
                rng.GetBytes(data);
                return string.Concat(Array.ConvertAll(data, x => x % 10));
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
