using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Collections.Generic;

namespace RearDoorApp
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
                    Console.WriteLine("Do you want to open the rear door or close the program?");
                    Console.WriteLine("1. Open rear door");
                    Console.WriteLine("2. Close the program");
                    Console.Write("Enter your choice (1 or 2): ");
                    string choice = Console.ReadLine();

                    if (choice == "1")
                    {
                        // Prompt user for username and password
                        Console.Write("Enter the chef username: ");
                        string inputUsername = Console.ReadLine();

                        Console.Write("Enter the rear door passcode (this will be randomized every time you enter it wrong and will also be randomized once the rear door opens): ");
                        string inputRearDoorPasscode = Console.ReadLine();

                        // Query the database to find the chef with the entered username
                        string query = "SELECT username, rearDoorKey FROM Chef WHERE username = @username";
                        using (SQLiteCommand command = new SQLiteCommand(query, connection))
                        {
                            command.Parameters.AddWithValue("@username", inputUsername);

                            using (SQLiteDataReader reader = command.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    // Retrieve the stored password for the given username
                                    string storedRearDoorPasscode = reader["rearDoorKey"].ToString();

                                    // Check credentials
                                    if (storedRearDoorPasscode == inputRearDoorPasscode)
                                    {
                                        Random random = new Random();
                                        int sixDigitNumber = random.Next(100000, 1000000);

                                        // Update the rear door key in the Chef table
                                        string updateRearDoorKeyQuery = "UPDATE Chef SET rearDoorKey = @rearDoorKey WHERE username = @username";

                                        using (SQLiteCommand updateRearDoorKeyCmd = new SQLiteCommand(updateRearDoorKeyQuery, connection))
                                        {
                                            updateRearDoorKeyCmd.Parameters.AddWithValue("@rearDoorKey", sixDigitNumber);
                                            updateRearDoorKeyCmd.Parameters.AddWithValue("@username", inputUsername);
                                            updateRearDoorKeyCmd.ExecuteNonQuery();
                                        }

                                        Console.WriteLine("Successfully opened rear door. Randomizing the rear door code...\n");
                                        while (true)
                                        {
                                            Console.WriteLine("Menu:");
                                            Console.WriteLine("1. Insert items");
                                            Console.WriteLine("2. Close the rear door");
                                            Console.Write("Enter your choice: ");
                                            string menuChoice = Console.ReadLine();

                                            if (menuChoice == "1")
                                            {
                                                Console.WriteLine("Enter the buy order you are delivering:");
                                                string deliveryBuyOrder = Console.ReadLine();

                                                // Query to check if the buy order exists for the logged-in chef
                                                string checkBuyOrderQuery = "SELECT COUNT(*) FROM BuyOrder WHERE buyOrderID = @buyOrderID AND chefUsername = @chefUsername";

                                                using (SQLiteCommand checkBuyOrderCmd = new SQLiteCommand(checkBuyOrderQuery, connection))
                                                {
                                                    checkBuyOrderCmd.Parameters.AddWithValue("@buyOrderID", deliveryBuyOrder);
                                                    checkBuyOrderCmd.Parameters.AddWithValue("@chefUsername", inputUsername);

                                                    int count = Convert.ToInt32(checkBuyOrderCmd.ExecuteScalar());

                                                    if (count > 0)
                                                    {
                                                        Console.WriteLine("Buy order found. You can proceed with the delivery.");
                                                        bool hasMoreItems = true;
                                                        Dictionary<string, int> deliveredItems = new Dictionary<string, int>();

                                                        while (hasMoreItems)
                                                        {
                                                            // Prompt for item details
                                                            Console.Write("Enter item name: ");
                                                            string itemName = Console.ReadLine();

                                                            Console.Write("Enter item quantity: ");
                                                            int itemQuantity;
                                                            while (!int.TryParse(Console.ReadLine(), out itemQuantity))
                                                            {
                                                                Console.WriteLine("Invalid quantity. Please enter a valid number.");
                                                                Console.Write("Enter item quantity: ");
                                                            }

                                                            Console.Write("Enter expiration date (DD/MM/YYYY): ");
                                                            string expirationDate = Console.ReadLine();
                                                            DateTime parsedDate;
                                                            while (!DateTime.TryParseExact(expirationDate, "dd/MM/yyyy", null, System.Globalization.DateTimeStyles.None, out parsedDate))
                                                            {
                                                                Console.WriteLine("Invalid date format. Please enter a valid date in DD/MM/YYYY format.");
                                                                Console.Write("Enter expiration date (DD/MM/YYYY): ");
                                                                expirationDate = Console.ReadLine();
                                                            }

                                                            // Insert the delivered item details into the FridgeItems table
                                                            string insertFridgeItemQuery = @"
                                                                        INSERT INTO FridgeItems (itemName, expirationDate, chefUsername, quantity, hasBeenAddedToHealthDocument, threshold)
                                                                        VALUES (@itemName, @expirationDate, @chefUsername, @quantity, 0, 0)";

                                                            using (SQLiteCommand insertFridgeItemCmd = new SQLiteCommand(insertFridgeItemQuery, connection))
                                                            {
                                                                insertFridgeItemCmd.Parameters.AddWithValue("@itemName", itemName);
                                                                insertFridgeItemCmd.Parameters.AddWithValue("@expirationDate", parsedDate.ToString("yyyy-MM-dd"));
                                                                insertFridgeItemCmd.Parameters.AddWithValue("@chefUsername", inputUsername);
                                                                insertFridgeItemCmd.Parameters.AddWithValue("@quantity", itemQuantity);
                                                                insertFridgeItemCmd.ExecuteNonQuery();
                                                            }

                                                            // Track delivered items
                                                            if (deliveredItems.ContainsKey(itemName))
                                                            {
                                                                deliveredItems[itemName] += itemQuantity;
                                                            }
                                                            else
                                                            {
                                                                deliveredItems[itemName] = itemQuantity;
                                                            }

                                                            // Ask if there are more items to deliver
                                                            bool validResponse = false;
                                                            while (!validResponse)
                                                            {
                                                                Console.Write("Do you have another item to deliver? (yes/no): ");
                                                                string moreItemsResponse = Console.ReadLine().ToLower();

                                                                if (moreItemsResponse == "yes")
                                                                {
                                                                    validResponse = true;
                                                                }
                                                                else if (moreItemsResponse == "no")
                                                                {
                                                                    validResponse = true;
                                                                    hasMoreItems = false;
                                                                }
                                                                else
                                                                {
                                                                    Console.WriteLine("Invalid response. Please enter 'yes' or 'no'.");
                                                                }
                                                            }
                                                        }

                                                        // Compare delivered items with the buy order items
                                                            string checkOrderItemsQuery = @"
                                                                        SELECT itemName, itemQuantity
                                                                        FROM OrderItem
                                                                        WHERE buyOrderID = @buyOrderID";

                                                        Dictionary<string, int> orderItems = new Dictionary<string, int>();

                                                        using (SQLiteCommand checkOrderItemsCmd = new SQLiteCommand(checkOrderItemsQuery, connection))
                                                        {
                                                            checkOrderItemsCmd.Parameters.AddWithValue("@buyOrderID", deliveryBuyOrder);
                                                            using (SQLiteDataReader buyOrderReader = checkOrderItemsCmd.ExecuteReader())
                                                            {
                                                                while (buyOrderReader.Read())
                                                                {
                                                                    string orderItemName = buyOrderReader["itemName"].ToString();
                                                                    int orderItemQuantity = Convert.ToInt32(buyOrderReader["itemQuantity"]);
                                                                    orderItems[orderItemName] = orderItemQuantity;
                                                                }
                                                            }
                                                        }

                                                        // Validate the delivery
                                                        bool allItemsMatch = true;

                                                        foreach (var deliveredItem in deliveredItems)
                                                        {
                                                            if (!orderItems.ContainsKey(deliveredItem.Key) || orderItems[deliveredItem.Key] != deliveredItem.Value)
                                                            {
                                                                allItemsMatch = false;
                                                                break;
                                                            }
                                                        }

                                                        if (allItemsMatch && deliveredItems.Count == orderItems.Count)
                                                        {
                                                            // Add notification row to the Notification table
                                                            string notificationMessage = $"Correct delivery. Buy order with ID: {deliveryBuyOrder} matches the specified buy order.";
                                                            string insertNotificationQuery = @"
                                                                        INSERT INTO Notification (dateOfNotification, notificationMessage, chefUsername)
                                                                        VALUES (DATE('now'), @notificationMessage, @chefUsername)";

                                                            using (SQLiteCommand insertNotificationCmd = new SQLiteCommand(insertNotificationQuery, connection))
                                                            {
                                                                insertNotificationCmd.Parameters.AddWithValue("@notificationMessage", notificationMessage);
                                                                insertNotificationCmd.Parameters.AddWithValue("@chefUsername", inputUsername);
                                                                insertNotificationCmd.ExecuteNonQuery();
                                                            }
                                                            Console.WriteLine("All items match the buy order. Notification sent to chef.");
                                                        }
                                                        else
                                                        {
                                                            // Add notification row to the Notification table
                                                            string notificationMessage = $"Incorrect delivery. Buy order with ID: {deliveryBuyOrder} does not match the specified buy order.";
                                                            string insertNotificationQuery = @"
                                                                        INSERT INTO Notification (dateOfNotification, notificationMessage, chefUsername)
                                                                        VALUES (DATE('now'), @notificationMessage, @chefUsername)";

                                                            using (SQLiteCommand insertNotificationCmd = new SQLiteCommand(insertNotificationQuery, connection))
                                                            {
                                                                insertNotificationCmd.Parameters.AddWithValue("@notificationMessage", notificationMessage);
                                                                insertNotificationCmd.Parameters.AddWithValue("@chefUsername", inputUsername);
                                                                insertNotificationCmd.ExecuteNonQuery();
                                                            }
                                                            Console.WriteLine("Some items do not match the buy order. Notification sent to chef.");
                                                        }
                                                    }
                                                    else
                                                    {
                                                        Console.WriteLine("No matching buy order found for the provided ID and the chef username.");
                                                    }
                                                }
                                            }
                                            else if (menuChoice == "2")
                                            {
                                                Console.WriteLine("Closing rear door...\n");
                                                break; // Exit the inner while loop to log out
                                            }
                                            else
                                            {
                                                Console.WriteLine("Invalid choice. Please enter 1 or 2.\n");
                                            }
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("Invalid rear door passcode. Randomizing the rear door code...\n");
                                        Random random = new Random();
                                        int sixDigitNumber = random.Next(100000, 1000000);

                                        // Update the rear door key in the Chef table
                                        string updateRearDoorKeyQuery = "UPDATE Chef SET rearDoorKey = @rearDoorKey WHERE username = @username";

                                        using (SQLiteCommand updateRearDoorKeyCmd = new SQLiteCommand(updateRearDoorKeyQuery, connection))
                                        {
                                            updateRearDoorKeyCmd.Parameters.AddWithValue("@rearDoorKey", sixDigitNumber);
                                            updateRearDoorKeyCmd.Parameters.AddWithValue("@username", inputUsername);
                                            updateRearDoorKeyCmd.ExecuteNonQuery();
                                        }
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
    }
}
