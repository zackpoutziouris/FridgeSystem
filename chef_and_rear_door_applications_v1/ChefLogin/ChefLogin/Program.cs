using System;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace ChefApp
{
    class Program
    {
        static void Main(string[] args)
        {
            string binDirectory = Directory.GetCurrentDirectory(); // bin\Debug\net8.0

            // Navigate up three levels to get the project root
            string projectDirectory = Directory.GetParent(Directory.GetParent(Directory.GetParent(Directory.GetParent(Directory.GetParent(binDirectory).FullName).FullName).FullName).FullName).FullName;

            // Combine the project directory with the "Data" folder and the "fridge-db.db" file
            string dbFilePath = Path.Combine(projectDirectory, "Data", "fridge-db.db");

            // Build the connection string
            string connectionString = $"Data Source={dbFilePath};Version=3;";
            using (SQLiteConnection connection = new SQLiteConnection(connectionString))
            {
                connection.Open();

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

                        // Query the database to find the chef with the entered username
                        string query = "SELECT username, password FROM Chef WHERE username = @username";
                        using (SQLiteCommand command = new SQLiteCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@username", inputUsername);

                            using (SQLiteDataReader reader = command.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    // Retrieve the stored password for the given username
                                    string storedPassword = reader["password"].ToString();

                                    // Check credentials
                                    if (storedPassword == inputPassword)
                                    {
                                        Console.WriteLine("Successfully logged in.\n");

                                        CheckThresholdsAndNotify(connection, inputUsername);

                                        while (true)
                                        {
                                            Console.WriteLine("Menu:");
                                            Console.WriteLine("1. View rear door pass code");
                                            Console.WriteLine("2. Change password");
                                            Console.WriteLine("3. Manage buy orders");
                                            Console.WriteLine("4. View notifications");
                                            Console.WriteLine("5. View and manage fridge items");
                                            Console.WriteLine("6. Log out");
                                            Console.Write("Enter your choice: ");
                                            string menuChoice = Console.ReadLine();

                                            if (menuChoice == "1")
                                            {
                                                // Display the rear door pass code (assuming it's stored in the same table)
                                                string passCodeQuery = "SELECT rearDoorKey FROM Chef WHERE username = @username";
                                                using (SQLiteCommand passCodeCommand = new SQLiteCommand(passCodeQuery, connection))
                                                {
                                                    passCodeCommand.Parameters.AddWithValue("@username", inputUsername);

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
                                                    updateCommand.Parameters.AddWithValue("@username", inputUsername);
                                                    updateCommand.ExecuteNonQuery();
                                                    Console.WriteLine("Password successfully changed.\n");
                                                }
                                            }
                                            else if (menuChoice == "3")
                                            {
                                                Console.WriteLine("1. View all previous buy orders");
                                                Console.WriteLine("2. Create a new buy order");
                                                Console.Write("Enter your choice: ");
                                                string manageChoice = Console.ReadLine();

                                                if (manageChoice == "1")
                                                {
                                                    // View all buy orders with items and dates
                                                    string viewOrdersQuery = @"
                                                            SELECT bo.buyOrderID, bo.orderDate, oi.itemName, oi.itemQuantity
                                                            FROM BuyOrder bo
                                                            JOIN OrderItem oi ON bo.buyOrderID = oi.buyOrderID
                                                            WHERE bo.chefUsername = @username
                                                            ORDER BY bo.buyOrderID";

                                                    using (SQLiteCommand buyOrderCommand = new SQLiteCommand(viewOrdersQuery, connection))
                                                    {
                                                        buyOrderCommand.Parameters.AddWithValue("@username", inputUsername);

                                                        using (SQLiteDataReader buyOrderReader = buyOrderCommand.ExecuteReader())
                                                        {
                                                            if (!buyOrderReader.HasRows)
                                                            {
                                                                Console.WriteLine("No buy orders found.\n");
                                                            }
                                                            else
                                                            {
                                                                Console.WriteLine("Buy Orders:\n");
                                                                int currentOrderID = -1;
                                                                while (buyOrderReader.Read())  // Use buyOrderReader here
                                                                {
                                                                    int buyOrderID = Convert.ToInt32(buyOrderReader["buyOrderID"]);
                                                                    string orderDate = buyOrderReader["orderDate"].ToString(); // Get the order date
                                                                    string itemName = buyOrderReader["itemName"].ToString();
                                                                    int itemQuantity = Convert.ToInt32(buyOrderReader["itemQuantity"]);

                                                                    // Only display the order ID and date once
                                                                    if (buyOrderID != currentOrderID)
                                                                    {
                                                                        if (currentOrderID != -1)
                                                                        {
                                                                            Console.WriteLine(); // Separate orders with an empty line
                                                                        }
                                                                        Console.WriteLine($"Buy order ID: {buyOrderID}, Date buy order was made: {orderDate}"); // Display order date
                                                                        currentOrderID = buyOrderID;
                                                                    }

                                                                    // Display items in the current order
                                                                    Console.WriteLine($"  Item: {itemName}, Quantity: {itemQuantity}");
                                                                }
                                                            }
                                                        }
                                                    }
                                                }
                                                else if (manageChoice == "2")
                                                {
                                                    // Create a new buy order
                                                    Console.Write("Enter the number of items to order: ");
                                                    int numberOfItems = int.Parse(Console.ReadLine());

                                                    // Insert new buy order (date is handled automatically by the database)
                                                    string insertBuyOrderQuery = "INSERT INTO BuyOrder (chefUsername) VALUES (@chefUsername); SELECT last_insert_rowid();";
                                                    int buyOrderID;

                                                    using (SQLiteCommand insertBuyOrderCmd = new SQLiteCommand(insertBuyOrderQuery, connection))
                                                    {
                                                        insertBuyOrderCmd.Parameters.AddWithValue("@chefUsername", inputUsername);
                                                        buyOrderID = Convert.ToInt32(insertBuyOrderCmd.ExecuteScalar());
                                                    }

                                                    // Insert items for the new buy order
                                                    for (int i = 0; i < numberOfItems; i++)
                                                    {
                                                        Console.Write("Enter item name: ");
                                                        string itemName = Console.ReadLine();

                                                        Console.Write("Enter item quantity: ");
                                                        int itemQuantity = int.Parse(Console.ReadLine());

                                                        string insertOrderItemQuery = "INSERT INTO OrderItem (buyOrderID, itemName, itemQuantity) VALUES (@buyOrderID, @itemName, @itemQuantity)";

                                                        using (SQLiteCommand insertOrderItemCmd = new SQLiteCommand(insertOrderItemQuery, connection))
                                                        {
                                                            insertOrderItemCmd.Parameters.AddWithValue("@buyOrderID", buyOrderID);
                                                            insertOrderItemCmd.Parameters.AddWithValue("@itemName", itemName);
                                                            insertOrderItemCmd.Parameters.AddWithValue("@itemQuantity", itemQuantity);
                                                            insertOrderItemCmd.ExecuteNonQuery();
                                                        }
                                                    }

                                                    Console.WriteLine("Buy order created successfully.\n");

                                                    // Insert a notification for the chef indicating the buy order has been created
                                                    string notificationMessage = "Buy order with ID: " + buyOrderID + " created";
                                                    string insertNotificationQuery = @"
                                                                INSERT INTO Notification (notificationMessage, chefUsername)
                                                                VALUES (@notificationMessage, @chefUsername);";

                                                    using (SQLiteCommand insertNotificationCmd = new SQLiteCommand(insertNotificationQuery, connection))
                                                    {
                                                        insertNotificationCmd.Parameters.AddWithValue("@notificationMessage", notificationMessage);
                                                        insertNotificationCmd.Parameters.AddWithValue("@chefUsername", inputUsername);
                                                        insertNotificationCmd.ExecuteNonQuery();
                                                    }
                                                }
                                                else
                                                {
                                                    Console.WriteLine("Invalid choice. Please enter 1 or 2.\n");
                                                }
                                            }
                                            else if (menuChoice == "4")
                                            {
                                                // View notifications for the logged-in chef
                                                string viewNotificationsQuery = @"
                                                            SELECT notificationID, dateOfNotification, notificationMessage
                                                            FROM Notification
                                                            WHERE chefUsername = @chefUsername
                                                            ORDER BY dateOfNotification DESC";  // Optional: order by date to show most recent first

                                                using (SQLiteCommand notificationCommand = new SQLiteCommand(viewNotificationsQuery, connection))
                                                {
                                                    notificationCommand.Parameters.AddWithValue("@chefUsername", inputUsername);

                                                    using (SQLiteDataReader notificationReader = notificationCommand.ExecuteReader())
                                                    {
                                                        if (!notificationReader.HasRows)
                                                        {
                                                            Console.WriteLine("No notifications found.");
                                                        }
                                                        else
                                                        {
                                                            Console.WriteLine("Notifications:");
                                                            while (notificationReader.Read())
                                                            {
                                                                int notificationID = Convert.ToInt32(notificationReader["notificationID"]);
                                                                string dateOfNotification = notificationReader["dateOfNotification"].ToString();
                                                                string notificationMessage = notificationReader["notificationMessage"].ToString();

                                                                // Display the notification details
                                                                Console.WriteLine($"Notification ID: {notificationID}");
                                                                Console.WriteLine($"Date: {dateOfNotification}");
                                                                Console.WriteLine($"Message: {notificationMessage}");
                                                                Console.WriteLine(); // Blank line to separate notifications
                                                            }
                                                        }
                                                    }
                                                }
                                            }
                                            else if (menuChoice == "5")
                                            {
                                                // Query to get all fridge items for the logged-in chef
                                                string viewFridgeItemsQuery = @"
                                                            SELECT itemName, expirationDate, quantity, threshold
                                                            FROM FridgeItems
                                                            WHERE chefUsername = @chefUsername
                                                            ORDER BY expirationDate"; // Sort by expiration date

                                                using (SQLiteCommand fridgeItemsCommand = new SQLiteCommand(viewFridgeItemsQuery, connection))
                                                {
                                                    fridgeItemsCommand.Parameters.AddWithValue("@chefUsername", inputUsername);

                                                    using (SQLiteDataReader fridgeItemsReader = fridgeItemsCommand.ExecuteReader())
                                                    {
                                                        if (!fridgeItemsReader.HasRows)
                                                        {
                                                            Console.WriteLine("No fridge items found for the logged-in chef.");
                                                        }
                                                        else
                                                        {
                                                            Console.WriteLine("Fridge Items:");
                                                            while (fridgeItemsReader.Read())
                                                            {
                                                                string itemName = fridgeItemsReader["itemName"].ToString();
                                                                string expirationDate = fridgeItemsReader["expirationDate"].ToString();
                                                                int quantity = Convert.ToInt32(fridgeItemsReader["quantity"]);
                                                                int threshold = Convert.ToInt32(fridgeItemsReader["threshold"]);

                                                                Console.WriteLine($"Item: {itemName}, Expiration Date: {expirationDate}, Quantity: {quantity}, Threshold: {threshold}");
                                                            }
                                                        }
                                                    }
                                                }

                                                bool continueManagingFridgeItems = true;

                                                while (continueManagingFridgeItems)
                                                {
                                                    Console.WriteLine("\nChoose an option:");
                                                    Console.WriteLine("1. Remove items from the fridge");
                                                    Console.WriteLine("2. Modify the notification threshold of items in the fridge");
                                                    Console.WriteLine("3. Return to the previous menu");
                                                    string manageChoice = Console.ReadLine();

                                                    switch (manageChoice)
                                                    {
                                                        case "1":
                                                            // Remove items from the fridge
                                                            Console.Write("Enter the name of the item you want to remove: ");
                                                            string removeItemName = Console.ReadLine();

                                                            Console.Write("Enter the quantity you want to remove: ");
                                                            int removeQuantity;
                                                            while (!int.TryParse(Console.ReadLine(), out removeQuantity))
                                                            {
                                                                Console.WriteLine("Invalid quantity. Please enter a valid number.");
                                                                Console.Write("Enter the quantity you want to remove: ");
                                                            }

                                                            // Update the quantity or remove the item if quantity becomes zero
                                                            string updateFridgeItemQuery = @"
                                                                        UPDATE FridgeItems
                                                                        SET quantity = quantity - @removeQuantity
                                                                        WHERE chefUsername = @chefUsername AND itemName = @itemName AND quantity >= @removeQuantity";

                                                            using (SQLiteCommand updateFridgeItemCmd = new SQLiteCommand(updateFridgeItemQuery, connection))
                                                            {
                                                                updateFridgeItemCmd.Parameters.AddWithValue("@removeQuantity", removeQuantity);
                                                                updateFridgeItemCmd.Parameters.AddWithValue("@chefUsername", inputUsername);
                                                                updateFridgeItemCmd.Parameters.AddWithValue("@itemName", removeItemName);

                                                                int rowsAffected = updateFridgeItemCmd.ExecuteNonQuery();
                                                                if (rowsAffected > 0)
                                                                {
                                                                    Console.WriteLine("Items removed successfully.");
                                                                }
                                                                else
                                                                {
                                                                    Console.WriteLine("Failed to remove items. Please check the item name and quantity.");
                                                                }
                                                            }

                                                            // Optionally, delete the item if quantity is zero
                                                            string deleteFridgeItemQuery = @"
                                                                        DELETE FROM FridgeItems
                                                                        WHERE chefUsername = @chefUsername AND itemName = @itemName AND quantity <= 0";

                                                            using (SQLiteCommand deleteFridgeItemCmd = new SQLiteCommand(deleteFridgeItemQuery, connection))
                                                            {
                                                                deleteFridgeItemCmd.Parameters.AddWithValue("@chefUsername", inputUsername);
                                                                deleteFridgeItemCmd.Parameters.AddWithValue("@itemName", removeItemName);
                                                                deleteFridgeItemCmd.ExecuteNonQuery();
                                                            }
                                                            break;

                                                        case "2":
                                                            // Modify the notification threshold
                                                            Console.Write("Enter the name of the item for which you want to modify the threshold: ");
                                                            string modifyItemName = Console.ReadLine();

                                                            Console.Write("Enter the new threshold value: ");
                                                            int newThreshold;
                                                            while (!int.TryParse(Console.ReadLine(), out newThreshold))
                                                            {
                                                                Console.WriteLine("Invalid threshold value. Please enter a valid number.");
                                                                Console.Write("Enter the new threshold value: ");
                                                            }

                                                            string updateThresholdQuery = @"
                                                                        UPDATE FridgeItems
                                                                        SET threshold = @newThreshold
                                                                        WHERE chefUsername = @chefUsername AND itemName = @itemName";

                                                            using (SQLiteCommand updateThresholdCmd = new SQLiteCommand(updateThresholdQuery, connection))
                                                            {
                                                                updateThresholdCmd.Parameters.AddWithValue("@newThreshold", newThreshold);
                                                                updateThresholdCmd.Parameters.AddWithValue("@chefUsername", inputUsername);
                                                                updateThresholdCmd.Parameters.AddWithValue("@itemName", modifyItemName);

                                                                int rowsAffected = updateThresholdCmd.ExecuteNonQuery();
                                                                if (rowsAffected > 0)
                                                                {
                                                                    Console.WriteLine("Threshold updated successfully.");
                                                                }
                                                                else
                                                                {
                                                                    Console.WriteLine("Failed to update threshold. Please check the item name.");
                                                                }
                                                            }
                                                            break;

                                                        case "3":
                                                            // Return to the previous menu
                                                            continueManagingFridgeItems = false;
                                                            break;

                                                        default:
                                                            Console.WriteLine("Invalid option. Please choose a valid option.");
                                                            break;
                                                    }
                                                }
                                            }
                                            else if (menuChoice == "6")
                                            {
                                                Console.WriteLine("Logging out...\n");
                                                break; // Exit the inner while loop to log out
                                            }
                                            else
                                            {
                                                Console.WriteLine("Invalid choice. Please enter 1, 2, 3, 4, 5 or 6.\n");
                                            }
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("Invalid password for this chef account.\n");
                                    }
                                }
                                else
                                {
                                    Console.WriteLine("Username not found.\n");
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

        // Function to check thresholds and notify the chef
        static void CheckThresholdsAndNotify(SQLiteConnection connection, string chefUsername)
        {
            // Dictionary to store item quantities with item names
            Dictionary<string, (int quantity, int threshold)> fridgeItems = new Dictionary<string, (int, int)>();

            // Query to get all fridge items for the logged-in chef
            string getFridgeItemsQuery = @"
    SELECT itemName, quantity, threshold
    FROM FridgeItems
    WHERE chefUsername = @chefUsername";

            using (SQLiteCommand fridgeItemsCommand = new SQLiteCommand(getFridgeItemsQuery, connection))
            {
                fridgeItemsCommand.Parameters.AddWithValue("@chefUsername", chefUsername);

                using (SQLiteDataReader fridgeItemsReader = fridgeItemsCommand.ExecuteReader())
                {
                    while (fridgeItemsReader.Read())
                    {
                        string itemName = fridgeItemsReader["itemName"].ToString();
                        int quantity = Convert.ToInt32(fridgeItemsReader["quantity"]);
                        int threshold = Convert.ToInt32(fridgeItemsReader["threshold"]);

                        // Add or update items in the dictionary
                        if (fridgeItems.ContainsKey(itemName))
                        {
                            var existing = fridgeItems[itemName];
                            fridgeItems[itemName] = (existing.quantity + quantity, threshold);
                        }
                        else
                        {
                            fridgeItems[itemName] = (quantity, threshold);
                        }
                    }
                }
            }

            // Check if the item quantity is below the threshold and notify
            foreach (var item in fridgeItems)
            {
                string itemName = item.Key;
                int quantity = item.Value.quantity;
                int threshold = item.Value.threshold;

                if (quantity < threshold)
                {
                    string notificationMessage = $"Alert: The quantity of {itemName} ({quantity}) is below the threshold ({threshold}).";

                    // Add notification to the Notification table
                    string insertNotificationQuery = @"
            INSERT INTO Notification (dateOfNotification, notificationMessage, chefUsername)
            VALUES (DATE('now'), @notificationMessage, @chefUsername)";

                    using (SQLiteCommand insertNotificationCmd = new SQLiteCommand(insertNotificationQuery, connection))
                    {
                        insertNotificationCmd.Parameters.AddWithValue("@notificationMessage", notificationMessage);
                        insertNotificationCmd.Parameters.AddWithValue("@chefUsername", chefUsername);
                        insertNotificationCmd.ExecuteNonQuery();
                    }
                }
            }
        }

    }
}


