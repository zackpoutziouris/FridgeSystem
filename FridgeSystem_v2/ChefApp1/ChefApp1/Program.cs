using System;
using System.Data;
using System.Data.SQLite;
using System.IO;
using System.Text.RegularExpressions;

namespace CheffApp1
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
                    Console.WriteLine("Do you want to log in as a head chef or close the program?");
                    Console.WriteLine("1. Log in as a head chef");
                    Console.WriteLine("2. Close the program");
                    Console.Write("Enter your choice (1 or 2): ");
                    string choice = Console.ReadLine();

                    if (choice == "1")
                    {
                        Chef chef = ChefLogin(connection);
                        if (chef != null)
                        {
                            // menu
                            while (true)
                            {

                                // make changes to health document and add notification if needed
                                chef.CheckHealthDoc(connection);

                                Console.WriteLine("Menu:");
                                Console.WriteLine("1. Create a buy order");
                                Console.WriteLine("2. View all active buy orders");
                                Console.WriteLine("3. Delete an active buy order");
                                Console.WriteLine("4. View all completed buy orders");
                                Console.WriteLine("5. Export an active buy order to a text file");
                                Console.WriteLine("6. Set a new restaurant address to be used on any new buy order you create");
                                Console.WriteLine("7. Change your head chef account password");
                                Console.WriteLine("8. View notifications");
                                Console.WriteLine("9. Approve incoming OTP requests");
                                Console.WriteLine("10. View and delete accepted OTP requests");
                                Console.WriteLine("11. View and manage your fridge items");
                                Console.WriteLine("12. Setup health document start and end date");
                                Console.WriteLine("13. Export health document");
                                Console.WriteLine("14. Log out");
                                Console.Write("Enter your choice: ");
                                string menuChoice = Console.ReadLine();

                                if (menuChoice == "1")
                                {
                                    chef.CreateBuyOrder(connection);
                                }
                                else if (menuChoice == "2")
                                {
                                    chef.ViewActiveBuyOrders(connection);
                                }
                                else if (menuChoice == "3")
                                {
                                    chef.DeleteActiveBuyOrder(connection);
                                }
                                else if (menuChoice == "4")
                                {
                                    chef.ViewCompletedBuyOrders(connection);
                                }
                                else if (menuChoice == "5")
                                {
                                    chef.ExportActiveBuyOrder(connection);
                                }
                                else if (menuChoice == "6")
                                {
                                    chef.SetRestaurantAddress(connection);
                                }
                                else if (menuChoice == "7")
                                {
                                    chef.ChangeChefPassword(connection);
                                }
                                else if (menuChoice == "8")
                                {
                                    chef.ViewNotifications(connection);
                                }
                                else if (menuChoice == "9")
                                {
                                    chef.ApproveOTPrequests(connection);
                                }
                                else if (menuChoice == "10")
                                {
                                    chef.ViewDeleteOTPrequests(connection);
                                }
                                else if (menuChoice == "11")
                                {
                                    chef.ManageFridgeItems(connection);
                                }
                                else if (menuChoice == "12")
                                {
                                    chef.SetupHealthDocument(connection);
                                }
                                else if (menuChoice == "13")
                                {
                                    chef.ExportHealthDocument(connection);
                                }
                                else if (menuChoice == "14")
                                {
                                    Console.WriteLine("Logging out...\n");
                                    break; // Exit the inner while loop to log out
                                }
                                else
                                {
                                    Console.WriteLine("Invalid choice. Please enter a number (1-14).\n");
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

        // chef login fucntion
        static Chef ChefLogin(SQLiteConnection connection)
        {
            // Prompt user for username and password
            Console.Write("Enter chef ID: ");
            string inputUsername = Console.ReadLine();

            Console.Write("Enter password: ");
            string inputPassword = Console.ReadLine();

            // Query the database to find the admin with the entered username
            string query = "SELECT chefID, chefPass FROM Chef WHERE chefID = @username";
            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                command.Parameters.AddWithValue("@username", inputUsername);
                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        // Retrieve the stored password for the given username
                        string storedPassword = reader["chefPass"].ToString();
                        // Check credentials
                        if (storedPassword == inputPassword)
                        {
                            Console.WriteLine("Successfully logged in.\n");
                            return new Chef(inputUsername, storedPassword);
                        }
                        else
                        {
                            Console.WriteLine("Invalid password. Please try again.\n");
                            return null;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Chef ID not found. Please try again.\n");
                        return null;
                    }
                }
            }
        }
    }

    // chef class
    class Chef
    {
        public string ChefID { get; }
        public string ChefPass { get; }

        public Chef(string chefID, string chefPass)
        {
            ChefID = chefID;
            ChefPass = chefPass;
        }

        // Chef create buy order method
        public void CreateBuyOrder(SQLiteConnection connection)
        {
            // Retrieve the restaurant address for the logged-in chef from the Chef table
            string restaurantAddress = string.Empty;
            string queryGetAddress = "SELECT restaurantAddress FROM Chef WHERE chefID = @chefID";
            using (SQLiteCommand command = new SQLiteCommand(queryGetAddress, connection))
            {
                command.Parameters.AddWithValue("@chefID", ChefID);
                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        restaurantAddress = reader["restaurantAddress"].ToString();
                    }
                    else
                    {
                        Console.WriteLine("Error: Chef ID not found in the database.\n");
                        return;
                    }
                }
            }

            // Prompt for buy order details
            string supplierName = string.Empty;
            while (string.IsNullOrWhiteSpace(supplierName)) // Ensure supplier name is not empty or just whitespace
            {
                Console.Write("Enter supplier name: ");
                supplierName = Console.ReadLine();

                if (string.IsNullOrWhiteSpace(supplierName))
                {
                    Console.WriteLine("Supplier name cannot be empty. Please try again.");
                }
            }

            // Generate a random 6-digit number for the activeBuyOrderID
            Random random = new Random();
            int activeBuyOrderID = random.Next(100000, 1000000); // Generates a number between 100000 and 999999
            bool isUnique = false;

            while (!isUnique)
            {
                activeBuyOrderID = random.Next(100000, 1000000); // Generates a number between 100000 and 999999

                // Check if the generated ID already exists in the ActiveBuyOrders table and the PastBuyOrders table
                string checkIdQuery = "SELECT COUNT(*) FROM ActiveBuyOrders WHERE activeBuyOrderID = @activeBuyOrderID";
                using (SQLiteCommand checkCommand = new SQLiteCommand(checkIdQuery, connection))
                {
                    checkCommand.Parameters.AddWithValue("@activeBuyOrderID", activeBuyOrderID);
                    int count = Convert.ToInt32(checkCommand.ExecuteScalar());

                    if (count == 0)
                    {
                        isUnique = true; // ID is unique, exit the loop
                    }
                }
            }

            // Insert new buy order into ActiveBuyOrders table
            string insertBuyOrderQuery = @"
                INSERT INTO ActiveBuyOrders (activeBuyOrderID, chefID, supplierName, restaurantAddress) 
                VALUES (@activeBuyOrderID, @chefID, @supplierName, @restaurantAddress);";

            using (SQLiteCommand command = new SQLiteCommand(insertBuyOrderQuery, connection))
            {
                command.Parameters.AddWithValue("@activeBuyOrderID", activeBuyOrderID);
                command.Parameters.AddWithValue("@chefID", ChefID);
                command.Parameters.AddWithValue("@supplierName", supplierName);
                command.Parameters.AddWithValue("@restaurantAddress", restaurantAddress);

                try
                {
                    command.ExecuteNonQuery();
                    Console.WriteLine("Buy order created successfully with ID: " + activeBuyOrderID + "\n");

                    // After the buy order is created, add a notification for the chef
                    string notificationMessage = $"Buy order with buy order ID: {activeBuyOrderID} created on {DateTime.Now:yyyy-MM-dd}";
                    string insertNotificationQuery = @"
                        INSERT INTO Notifications (notificationMessage, chefID) 
                        VALUES (@notificationMessage, @chefID);";

                    using (SQLiteCommand notificationCommand = new SQLiteCommand(insertNotificationQuery, connection))
                    {
                        notificationCommand.Parameters.AddWithValue("@notificationMessage", notificationMessage);
                        notificationCommand.Parameters.AddWithValue("@chefID", ChefID);

                        notificationCommand.ExecuteNonQuery();
                        Console.WriteLine("Notification added successfully.\n");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error creating buy order: {ex.Message}\n");
                }
            }

            // Prompt for order items
            while (true)
            {
                string itemName = string.Empty;
                while (string.IsNullOrWhiteSpace(itemName)) // Ensure item name is not empty or just whitespace
                {
                    Console.Write("Enter item name (or 'done' to finish): ");
                    itemName = Console.ReadLine();

                    if (itemName.ToLower() == "done")
                    {
                        break;
                    }
                    else if (string.IsNullOrWhiteSpace(itemName))
                    {
                        Console.WriteLine("Item name cannot be empty. Please enter a valid item name.");
                    }
                }

                if (itemName.ToLower() == "done")
                {
                    break;
                }

                int itemQuantity;
                while (true)
                {
                    Console.Write("Enter item quantity: ");
                    string inputQuantity = Console.ReadLine();

                    // Check if the input is a valid positive integer
                    if (int.TryParse(inputQuantity, out itemQuantity) && itemQuantity > 0)
                    {
                        break; // Exit the loop if valid quantity is entered
                    }
                    else
                    {
                        Console.WriteLine("Please enter a valid positive integer for item quantity.");
                    }
                }

                // Insert order item into ActiveOrderItems table
                string insertOrderItemQuery = @"
                    INSERT INTO ActiveOrderItems (activeBuyOrderID, itemName, itemQuantity) 
                    VALUES (@activeBuyOrderID, @itemName, @itemQuantity);";

                using (SQLiteCommand command = new SQLiteCommand(insertOrderItemQuery, connection))
                {
                    command.Parameters.AddWithValue("@activeBuyOrderID", activeBuyOrderID);
                    command.Parameters.AddWithValue("@itemName", itemName);
                    command.Parameters.AddWithValue("@itemQuantity", itemQuantity);

                    command.ExecuteNonQuery();
                }
            }

            Console.WriteLine("Buy order and order items created successfully.\n");
        }

        // Chef view active buy orders method
        public void ViewActiveBuyOrders(SQLiteConnection connection)
        {
            // Query to get all active buy orders for the logged-in chef
            string queryBuyOrders = @"
                SELECT activeBuyOrderID, supplierName, restaurantAddress, orderDate 
                FROM ActiveBuyOrders 
                WHERE chefID = @chefID
                ORDER BY orderDate DESC;";

            using (SQLiteCommand command = new SQLiteCommand(queryBuyOrders, connection))
            {
                command.Parameters.AddWithValue("@chefID", ChefID);

                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        Console.WriteLine("Active Buy Orders for Chef ID: " + ChefID + "\n");

                        while (reader.Read())
                        {
                            // For each buy order, get details
                            int activeBuyOrderID = Convert.ToInt32(reader["activeBuyOrderID"]);
                            string supplierName = reader["supplierName"].ToString();
                            string restaurantAddress = reader["restaurantAddress"].ToString();
                            string orderDate = reader["orderDate"].ToString();

                            Console.WriteLine($"Buy order ID: {activeBuyOrderID}");
                            Console.WriteLine($"Supplier: {supplierName}");
                            Console.WriteLine($"Restaurant Address: {restaurantAddress}");
                            Console.WriteLine($"Order Date: {orderDate}");
                            Console.WriteLine("Items in this order:");

                            // Query to get the items for the current buy order
                            string queryItems = @"
                                SELECT itemName, itemQuantity 
                                FROM ActiveOrderItems 
                                WHERE activeBuyOrderID = @activeBuyOrderID;";

                            using (SQLiteCommand itemCommand = new SQLiteCommand(queryItems, connection))
                            {
                                itemCommand.Parameters.AddWithValue("@activeBuyOrderID", activeBuyOrderID);

                                using (SQLiteDataReader itemReader = itemCommand.ExecuteReader())
                                {
                                    if (itemReader.HasRows)
                                    {
                                        while (itemReader.Read())
                                        {
                                            string itemName = itemReader["itemName"].ToString();
                                            int itemQuantity = Convert.ToInt32(itemReader["itemQuantity"]);
                                            Console.WriteLine($" - {itemName} (Quantity: {itemQuantity})");
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("  No items found for this order.");
                                    }
                                }
                            }

                            Console.WriteLine(); // Add a space between orders
                        }
                    }
                    else
                    {
                        Console.WriteLine("No active buy orders found for this chef.");
                    }
                }
            }
        }

        // Chef delete an active buy order method
        public void DeleteActiveBuyOrder(SQLiteConnection connection)
        {
            // Prompt the chef for the active buy order ID they want to delete
            Console.Write("Enter the active Buy Order ID you want to delete: ");
            string inputBuyOrderID = Console.ReadLine();

            // Ensure the input is a valid integer
            if (!int.TryParse(inputBuyOrderID, out int activeBuyOrderID))
            {
                Console.WriteLine("Invalid input. Please enter a valid number for the Buy Order ID.");
                return;
            }

            // Check if the buy order ID exists for the currently logged-in chef
            string checkExistenceQuery = "SELECT COUNT(*) FROM ActiveBuyOrders WHERE activeBuyOrderID = @activeBuyOrderID AND chefID = @chefID";
            using (SQLiteCommand checkCommand = new SQLiteCommand(checkExistenceQuery, connection))
            {
                checkCommand.Parameters.AddWithValue("@activeBuyOrderID", activeBuyOrderID);
                checkCommand.Parameters.AddWithValue("@chefID", ChefID);

                int count = Convert.ToInt32(checkCommand.ExecuteScalar());

                if (count == 0)
                {
                    Console.WriteLine("Error: No active buy order found with this ID for the currently logged-in chef.");
                    return;
                }
            }

            // Delete all order items for the given active buy order ID
            string deleteItemsQuery = "DELETE FROM ActiveOrderItems WHERE activeBuyOrderID = @activeBuyOrderID";
            using (SQLiteCommand deleteItemsCommand = new SQLiteCommand(deleteItemsQuery, connection))
            {
                deleteItemsCommand.Parameters.AddWithValue("@activeBuyOrderID", activeBuyOrderID);

                try
                {
                    int rowsAffectedItems = deleteItemsCommand.ExecuteNonQuery();
                    if (rowsAffectedItems > 0)
                    {
                        Console.WriteLine($"Deleted {rowsAffectedItems} items associated with Buy Order ID {activeBuyOrderID}.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error deleting order items: {ex.Message}");
                    return; // Stop the deletion process if an error occurs
                }
            }

            // Delete any associated rows in the OTPRequests table
            string deleteOTPRequestsQuery = "DELETE FROM OTPRequests WHERE activeBuyOrderID = @activeBuyOrderID";
            using (SQLiteCommand deleteOTPRequestsCommand = new SQLiteCommand(deleteOTPRequestsQuery, connection))
            {
                deleteOTPRequestsCommand.Parameters.AddWithValue("@activeBuyOrderID", activeBuyOrderID);

                try
                {
                    int rowsAffectedOTPRequests = deleteOTPRequestsCommand.ExecuteNonQuery();
                    if (rowsAffectedOTPRequests > 0)
                    {
                        Console.WriteLine($"Deleted {rowsAffectedOTPRequests} OTP requests associated with Buy Order ID {activeBuyOrderID}.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error deleting OTP requests: {ex.Message}");
                    return; // Stop the deletion process if an error occurs
                }
            }

            // Now proceed to delete the buy order from the ActiveBuyOrders table
            string deleteOrderQuery = "DELETE FROM ActiveBuyOrders WHERE activeBuyOrderID = @activeBuyOrderID AND chefID = @chefID";
            using (SQLiteCommand deleteOrderCommand = new SQLiteCommand(deleteOrderQuery, connection))
            {
                deleteOrderCommand.Parameters.AddWithValue("@activeBuyOrderID", activeBuyOrderID);
                deleteOrderCommand.Parameters.AddWithValue("@chefID", ChefID);

                try
                {
                    int rowsAffectedOrder = deleteOrderCommand.ExecuteNonQuery();
                    if (rowsAffectedOrder > 0)
                    {
                        Console.WriteLine($"Buy order with ID {activeBuyOrderID} has been deleted successfully.");

                        // Insert a notification for the chef
                        string insertNotificationQuery = @"
                    INSERT INTO Notifications (chefID, notificationMessage) 
                    VALUES (@chefID, @notificationMessage);";

                        using (SQLiteCommand insertNotificationCommand = new SQLiteCommand(insertNotificationQuery, connection))
                        {
                            insertNotificationCommand.Parameters.AddWithValue("@chefID", ChefID);
                            insertNotificationCommand.Parameters.AddWithValue("@notificationMessage", $"Buy order with ID: {activeBuyOrderID} deleted on {DateTime.Now:yyyy-MM-dd HH:mm:ss}");

                            insertNotificationCommand.ExecuteNonQuery();
                            Console.WriteLine("Notification has been created for the deletion of the buy order.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("Error: Failed to delete the buy order.");
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error deleting buy order: {ex.Message}");
                }
            }
        }

        // Chef view completed buy orders method
        public void ViewCompletedBuyOrders(SQLiteConnection connection)
        {
            // Query to get all active buy orders for the logged-in chef
            string queryBuyOrders = @"
                SELECT completedBuyOrderID, supplierName, restaurantAddress, orderDate 
                FROM CompletedBuyOrders 
                WHERE chefID = @chefID
                ORDER BY orderDate DESC;";

            using (SQLiteCommand command = new SQLiteCommand(queryBuyOrders, connection))
            {
                command.Parameters.AddWithValue("@chefID", ChefID);

                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    if (reader.HasRows)
                    {
                        Console.WriteLine("Completed Buy Orders for Chef ID: " + ChefID + "\n");

                        while (reader.Read())
                        {
                            // For each buy order, get details
                            int completedBuyOrderID = Convert.ToInt32(reader["completedBuyOrderID"]);
                            string supplierName = reader["supplierName"].ToString();
                            string restaurantAddress = reader["restaurantAddress"].ToString();
                            string orderDate = reader["orderDate"].ToString();

                            Console.WriteLine($"Buy order ID: {completedBuyOrderID}");
                            Console.WriteLine($"Supplier: {supplierName}");
                            Console.WriteLine($"Restaurant Address: {restaurantAddress}");
                            Console.WriteLine($"Order Date: {orderDate}");
                            Console.WriteLine("Items in this order:");

                            // Query to get the items for the current buy order
                            string queryItems = @"
                                SELECT itemName, itemQuantity, quantityDelivered
                                FROM CompletedOrderItems 
                                WHERE completedBuyOrderID = @completedBuyOrderID;";

                            using (SQLiteCommand itemCommand = new SQLiteCommand(queryItems, connection))
                            {
                                itemCommand.Parameters.AddWithValue("@completedBuyOrderID", completedBuyOrderID);

                                using (SQLiteDataReader itemReader = itemCommand.ExecuteReader())
                                {
                                    if (itemReader.HasRows)
                                    {
                                        while (itemReader.Read())
                                        {
                                            string itemName = itemReader["itemName"].ToString();
                                            int itemQuantity = Convert.ToInt32(itemReader["itemQuantity"]);
                                            int itemQuantityDelivered = Convert.ToInt32(itemReader["quantityDelivered"]);
                                            Console.WriteLine($" - {itemName} (Quantity ordered: {itemQuantity}) (Quantity delivered: {itemQuantityDelivered})");
                                        }
                                    }
                                    else
                                    {
                                        Console.WriteLine("  No items found for this order.");
                                    }
                                }
                            }

                            Console.WriteLine(); // Add a space between orders
                        }
                    }
                    else
                    {
                        Console.WriteLine("No completed buy orders found for this chef.");
                    }
                }
            }
        }

        // Chef export an active buy order as a text file method
        public void ExportActiveBuyOrder(SQLiteConnection connection)
        {
            // Prompt the chef to enter the activeBuyOrderID to export
            Console.Write("Enter the Active Buy Order ID you want to export: ");
            string inputOrderID = Console.ReadLine();

            // Check if the input is a valid integer
            if (!int.TryParse(inputOrderID, out int activeBuyOrderID))
            {
                Console.WriteLine("Invalid Order ID. Please enter a valid number.");
                return;
            }

            // Query to check if the activeBuyOrderID exists for the logged-in chef
            string queryCheckOrder = @"
                SELECT activeBuyOrderID, supplierName, restaurantAddress, orderDate 
                FROM ActiveBuyOrders 
                WHERE chefID = @chefID AND activeBuyOrderID = @activeBuyOrderID;";

            using (SQLiteCommand command = new SQLiteCommand(queryCheckOrder, connection))
            {
                command.Parameters.AddWithValue("@chefID", ChefID);
                command.Parameters.AddWithValue("@activeBuyOrderID", activeBuyOrderID);

                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        // Retrieve the details of the buy order
                        string supplierName = reader["supplierName"].ToString();
                        string restaurantAddress = reader["restaurantAddress"].ToString();
                        string orderDate = reader["orderDate"].ToString();

                        // Create or overwrite a text file to export the order details
                        string binDirectory = Directory.GetCurrentDirectory();
                        string projectDirectory = Directory.GetParent(Directory.GetParent(Directory.GetParent(Directory.GetParent(Directory.GetParent(binDirectory).FullName).FullName).FullName).FullName).FullName;
                        string exportedBuyOrderPath = Path.Combine(projectDirectory, "ExportedBuyOrders");

                        string filePath = Path.Combine(exportedBuyOrderPath, $"BuyOrder_{activeBuyOrderID}.txt");

                        using (StreamWriter writer = new StreamWriter(filePath))
                        {
                            writer.WriteLine($"Active Buy Order ID: {activeBuyOrderID}");
                            writer.WriteLine($"Supplier: {supplierName}");
                            writer.WriteLine($"Restaurant Address: {restaurantAddress}");
                            writer.WriteLine($"Restaurant fridge ID: {ChefID}");
                            writer.WriteLine($"Order Date: {orderDate}");
                            writer.WriteLine("Items in this order:");

                            // Query to get items for the active buy order
                            string queryItems = @"
                                SELECT itemName, itemQuantity 
                                FROM ActiveOrderItems 
                                WHERE activeBuyOrderID = @activeBuyOrderID;";

                            using (SQLiteCommand itemCommand = new SQLiteCommand(queryItems, connection))
                            {
                                itemCommand.Parameters.AddWithValue("@activeBuyOrderID", activeBuyOrderID);

                                using (SQLiteDataReader itemReader = itemCommand.ExecuteReader())
                                {
                                    if (itemReader.HasRows)
                                    {
                                        while (itemReader.Read())
                                        {
                                            string itemName = itemReader["itemName"].ToString();
                                            int itemQuantity = Convert.ToInt32(itemReader["itemQuantity"]);
                                            writer.WriteLine($" - {itemName} (Quantity: {itemQuantity})");
                                        }
                                    }
                                    else
                                    {
                                        writer.WriteLine("  No items found for this order.");
                                    }
                                }
                            }
                        }

                        Console.WriteLine($"The details of the Active Buy Order ID {activeBuyOrderID} have been successfully exported to {filePath}");
                    }
                    else
                    {
                        Console.WriteLine("No such order found for the logged-in chef with the given Active Buy Order ID.");
                    }
                }
            }
        }

        // Chef set restaurant address method
        public void SetRestaurantAddress(SQLiteConnection connection)
        {
            // Retrieve the current restaurant address for the logged-in chef
            string currentRestaurantAddress = string.Empty;
            string queryGetAddress = "SELECT restaurantAddress FROM Chef WHERE chefID = @chefID";

            using (SQLiteCommand command = new SQLiteCommand(queryGetAddress, connection))
            {
                command.Parameters.AddWithValue("@chefID", ChefID);
                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        currentRestaurantAddress = reader["restaurantAddress"].ToString();
                    }
                    else
                    {
                        Console.WriteLine("Error: Chef ID not found in the database.\n");
                        return;
                    }
                }
            }

            // Display the current restaurant address to the chef
            Console.WriteLine($"Current restaurant address: {currentRestaurantAddress}");

            // Ask the chef if they want to update the address
            Console.Write("Do you want to update the restaurant address? (yes/no): ");
            string response = Console.ReadLine().ToLower();

            if (response == "yes")
            {
                // Prompt the chef for the new restaurant address
                Console.Write("Enter the new restaurant address: ");
                string newRestaurantAddress = Console.ReadLine();

                // Use the static function to validate the address
                if (!IsValidPostcode(newRestaurantAddress))
                {
                    return; // Address is invalid, exit the method
                }

                // Update the restaurantAddress in the Chef table for the logged-in chef
                string updateQuery = "UPDATE Chef SET restaurantAddress = @newRestaurantAddress WHERE chefID = @chefID";

                using (SQLiteCommand updateCommand = new SQLiteCommand(updateQuery, connection))
                {
                    updateCommand.Parameters.AddWithValue("@newRestaurantAddress", newRestaurantAddress);
                    updateCommand.Parameters.AddWithValue("@chefID", ChefID);

                    try
                    {
                        int rowsAffected = updateCommand.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            Console.WriteLine("Restaurant address updated successfully.\n");
                        }
                        else
                        {
                            Console.WriteLine("Error updating restaurant address.\n");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error updating restaurant address: {ex.Message}\n");
                    }
                }
            }
            else if (response == "no")
            {
                Console.WriteLine("Restaurant address update cancelled.\n");
            }
            else
            {
                Console.WriteLine("Invalid response. Please enter 'yes' or 'no'.\n");
            }
        }

        // Chef change password method
        public void ChangeChefPassword(SQLiteConnection connection)
        {
            // Ask the chef if they want to change their password
            Console.Write("Do you want to change your password? (yes/no): ");
            string response = Console.ReadLine().ToLower();

            if (response == "yes")
            {
                // Prompt the chef to enter the new password
                Console.Write("Enter your new password: ");
                string newPassword = Console.ReadLine();

                // Validate the new password (non-empty check)
                if (string.IsNullOrEmpty(newPassword))
                {
                    Console.WriteLine("Error: Password cannot be empty. Please try again.");
                    return;
                }

                // Update the password in the Chef table for the currently logged-in chef
                string updateQuery = "UPDATE Chef SET chefPass = @newPassword WHERE chefID = @chefID";

                using (SQLiteCommand updateCommand = new SQLiteCommand(updateQuery, connection))
                {
                    updateCommand.Parameters.AddWithValue("@newPassword", newPassword);
                    updateCommand.Parameters.AddWithValue("@chefID", ChefID);

                    try
                    {
                        int rowsAffected = updateCommand.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            Console.WriteLine("Password updated successfully.\n");
                        }
                        else
                        {
                            Console.WriteLine("Error updating password. Please try again.\n");
                        }
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error changing password: {ex.Message}\n");
                    }
                }
            }
            else if (response == "no")
            {
                Console.WriteLine("Password change cancelled.\n");
            }
            else
            {
                Console.WriteLine("Invalid response. Please enter 'yes' or 'no'.\n");
            }
        }

        // Chef view notifications method
        public void ViewNotifications(SQLiteConnection connection)
        {
            // Query to get all notifications for the logged-in chef
            string query = "SELECT notificationID, dateOfNotification, notificationMessage FROM Notifications WHERE chefID = @chefID ORDER BY dateOfNotification DESC";

            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                command.Parameters.AddWithValue("@chefID", ChefID);

                try
                {
                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        // Check if there are any notifications for the chef
                        if (reader.HasRows)
                        {
                            Console.WriteLine("\nNotifications:");
                            while (reader.Read())
                            {
                                int notificationID = Convert.ToInt32(reader["notificationID"]);
                                string dateOfNotification = reader["dateOfNotification"].ToString();
                                string notificationMessage = reader["notificationMessage"].ToString();

                                // Display the notification details
                                Console.WriteLine($"Notification ID: {notificationID}");
                                Console.WriteLine($"Date: {dateOfNotification}");
                                Console.WriteLine($"Message: {notificationMessage}\n");
                            }

                            // Ask the user if they want to clear notifications or return to the previous menu
                            Console.WriteLine("What would you like to do?");
                            Console.WriteLine("1. Clear all notifications");
                            Console.WriteLine("2. Return to previous menu");
                            string choice = Console.ReadLine().Trim();

                            switch (choice)
                            {
                                case "1":
                                    ClearNotifications(connection, ChefID);
                                    Console.WriteLine("All notifications cleared.");
                                    break;
                                case "2":
                                    Console.WriteLine("Returning to previous menu.");
                                    break;
                                default:
                                    Console.WriteLine("Invalid choice. Returning to previous menu.");
                                    break;
                            }
                        }
                        else
                        {
                            Console.WriteLine("No notifications found for the currently logged-in chef.");
                        }
                    }
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error retrieving notifications: {ex.Message}");
                }
            }
        }

        // clear notifications if the chef wants to
        private void ClearNotifications(SQLiteConnection connection, string chefID)
        {
            // Query to delete all notifications for the specified chefID
            string deleteQuery = "DELETE FROM Notifications WHERE chefID = @chefID";

            using (SQLiteCommand deleteCommand = new SQLiteCommand(deleteQuery, connection))
            {
                deleteCommand.Parameters.AddWithValue("@chefID", chefID);

                try
                {
                    deleteCommand.ExecuteNonQuery();
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error clearing notifications: {ex.Message}");
                }
            }
        }

        // Chef approve OTP requests method
        public void ApproveOTPrequests(SQLiteConnection connection)
        {
            // Step 1: Fetch all OTP requests for this chefID where accepted is 0
            string fetchRequestsQuery = "SELECT ottpRequestID, driverID, driverFullName, activeBuyOrderID FROM OTPRequests WHERE chefID = @chefID AND accepted = 0";
            List<(int, string, string, int)> requests = new List<(int, string, string, int)>();

            using (SQLiteCommand fetchRequestsCommand = new SQLiteCommand(fetchRequestsQuery, connection))
            {
                fetchRequestsCommand.Parameters.AddWithValue("@chefID", ChefID);
                using (SQLiteDataReader reader = fetchRequestsCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int ottpRequestID = reader.GetInt32(0);
                        string driverID = reader.GetString(1);
                        string driverFullName = reader.GetString(2);
                        int activeBuyOrderID = reader.GetInt32(3);
                        requests.Add((ottpRequestID, driverID, driverFullName, activeBuyOrderID));
                    }
                }
            }

            // Step 2: Display the requests to the chef
            if (requests.Count == 0)
            {
                Console.WriteLine("No pending OTP requests found.");
                return;
            }

            Console.WriteLine("Pending OTP Requests:");
            for (int i = 0; i < requests.Count; i++)
            {
                var request = requests[i];
                Console.WriteLine($"{i + 1}. Request ID: {request.Item1}, Driver ID: {request.Item2}, Driver Full Name: {request.Item3}, Active Buy Order ID: {request.Item4}");
            }
            Console.WriteLine($"{requests.Count + 1}. Return to previous menu");

            // Step 3: Prompt the chef to select a request to approve, decline or return to the previous menu
            Console.Write("Select the number of the request you want to approve, decline, or enter the number to return to the previous menu: ");
            int choice;
            while (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > requests.Count + 1)
            {
                Console.Write("Invalid choice. Please enter a valid number: ");
            }

            if (choice == requests.Count + 1)
            {
                Console.WriteLine("Returning to previous menu...");
                return;
            }

            // Step 4: Get the selected request
            var selectedRequest = requests[choice - 1];
            Console.WriteLine($"You selected Request ID: {selectedRequest.Item1}. Driver: {selectedRequest.Item3}. Active Buy Order ID: {selectedRequest.Item4}");

            // Step 5: Ask if the chef wants to approve or decline
            Console.WriteLine("Do you want to approve or decline this request?");
            Console.WriteLine("1. Approve");
            Console.WriteLine("2. Decline");
            Console.Write("Enter your choice: ");
            string approvalChoice = Console.ReadLine();

            if (approvalChoice == "1")
            {
                // Approve the selected request
                string updateRequestQuery = "UPDATE OTPRequests SET accepted = 1 WHERE ottpRequestID = @ottpRequestID";
                using (SQLiteCommand updateRequestCommand = new SQLiteCommand(updateRequestQuery, connection))
                {
                    updateRequestCommand.Parameters.AddWithValue("@ottpRequestID", selectedRequest.Item1);
                    try
                    {
                        updateRequestCommand.ExecuteNonQuery();
                        Console.WriteLine("OTP request has been successfully approved.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error approving OTP request: {ex.Message}");
                    }
                }
            }
            else if (approvalChoice == "2")
            {
                // Decline the selected request by deleting the row
                string deleteRequestQuery = "DELETE FROM OTPRequests WHERE ottpRequestID = @ottpRequestID";
                using (SQLiteCommand deleteRequestCommand = new SQLiteCommand(deleteRequestQuery, connection))
                {
                    deleteRequestCommand.Parameters.AddWithValue("@ottpRequestID", selectedRequest.Item1);
                    try
                    {
                        deleteRequestCommand.ExecuteNonQuery();
                        Console.WriteLine("OTP request has been successfully declined and removed.");
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error declining OTP request: {ex.Message}");
                    }
                }
            }
            else
            {
                Console.WriteLine("Invalid choice. Returning to previous menu...");
            }
        }

        // Chef view and delete accepted OTP requests method
        public void ViewDeleteOTPrequests(SQLiteConnection connection)
        {
            // Step 1: Fetch all OTP requests for this chefID where accepted is 1
            string fetchRequestsQuery = "SELECT ottpRequestID, driverID, driverFullName, activeBuyOrderID FROM OTPRequests WHERE chefID = @chefID AND accepted = 1";
            List<(int, string, string, int)> requests = new List<(int, string, string, int)>();

            using (SQLiteCommand fetchRequestsCommand = new SQLiteCommand(fetchRequestsQuery, connection))
            {
                fetchRequestsCommand.Parameters.AddWithValue("@chefID", ChefID);
                using (SQLiteDataReader reader = fetchRequestsCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int ottpRequestID = reader.GetInt32(0);
                        string driverID = reader.GetString(1);
                        string driverFullName = reader.GetString(2);
                        int activeBuyOrderID = reader.GetInt32(3);
                        requests.Add((ottpRequestID, driverID, driverFullName, activeBuyOrderID));
                    }
                }
            }

            // Step 2: Display the requests to the chef
            if (requests.Count == 0)
            {
                Console.WriteLine("No approved OTP requests found.");
                return;
            }

            Console.WriteLine("Approved OTP Requests:");
            for (int i = 0; i < requests.Count; i++)
            {
                var request = requests[i];
                Console.WriteLine($"{i + 1}. Request ID: {request.Item1}, Driver ID: {request.Item2}, Driver Full Name: {request.Item3}, Active Buy Order ID: {request.Item4}");
            }
            Console.WriteLine($"{requests.Count + 1}. Return to previous menu");

            // Step 3: Prompt the chef to select a request to delete or return to the previous menu
            Console.Write("Select the number of the request you want to delete or enter the number to return to the previous menu: ");
            int choice;
            while (!int.TryParse(Console.ReadLine(), out choice) || choice < 1 || choice > requests.Count + 1)
            {
                Console.Write("Invalid choice. Please enter a valid number: ");
            }

            if (choice == requests.Count + 1)
            {
                Console.WriteLine("Returning to previous menu...");
                return;
            }

            // Step 4: Delete the selected request
            var selectedRequest = requests[choice - 1];
            string deleteRequestQuery = "DELETE FROM OTPRequests WHERE ottpRequestID = @ottpRequestID";

            using (SQLiteCommand deleteRequestCommand = new SQLiteCommand(deleteRequestQuery, connection))
            {
                deleteRequestCommand.Parameters.AddWithValue("@ottpRequestID", selectedRequest.Item1);
                try
                {
                    deleteRequestCommand.ExecuteNonQuery();
                    Console.WriteLine("OTP request has been successfully deleted.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error deleting OTP request: {ex.Message}");
                }
            }
        }

        // Chef manage fridge items method
        public void ManageFridgeItems(SQLiteConnection connection)
        {
            // Display current items in the fridge for the chefID
            string query = "SELECT itemName, expirationDate, itemQuantity, threshold FROM FridgeItems WHERE chefID = @chefID";
            List<(string itemName, string expirationDate)> items = new List<(string itemName, string expirationDate)>();
            using (SQLiteCommand cmd = new SQLiteCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@chefID", ChefID);
                using (SQLiteDataReader reader = cmd.ExecuteReader())
                {
                    Console.WriteLine("Current items in the fridge:");
                    int index = 1;
                    while (reader.Read())
                    {
                        Console.WriteLine($"{index}. Name: {reader["itemName"]}, Expiration Date: {reader["expirationDate"]}, Quantity: {reader["itemQuantity"]}, threshold: {reader["threshold"]}");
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
                Console.WriteLine("4. Modify the threshold of an item");
                Console.WriteLine("5. Exit to previous menu");
                string action = Console.ReadLine().Trim();

                switch (action)
                {
                    case "1":
                        InsertExistingItem(connection, ChefID, items);
                        break;
                    case "2":
                        InsertNewItem(connection, ChefID);
                        break;
                    case "3":
                        RemoveItem(connection, ChefID, items);
                        CheckThresholds(connection);
                        break;
                    case "4":
                        ModifyThreshold(connection, ChefID, items);
                        CheckThresholds(connection);
                        break;
                    case "5":
                        continueManaging = false;
                        Console.WriteLine("Exiting to the previous menu.");
                        break;
                    default:
                        Console.WriteLine("Invalid action. Please enter '1', '2', '3', or '4'.");
                        break;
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

            var itemToRemove = items[itemIndex - 1];
            int currentQuantity = GetCurrentQuantity(conn, chefID, itemToRemove.itemName, itemToRemove.expirationDate);

            int quantity;
            do
            {
                Console.WriteLine($"Enter quantity (current quantity: {currentQuantity}):");
            } while (!IsValidQuantity(Console.ReadLine().Trim(), out quantity) || quantity > currentQuantity);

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

        // get the current quantity of an item in the fridge
        static int GetCurrentQuantity(SQLiteConnection conn, string chefID, string itemName, string expirationDate)
        {
            string query = "SELECT itemQuantity FROM FridgeItems WHERE chefID = @chefID AND itemName = @itemName AND expirationDate = @expirationDate";
            using (SQLiteCommand cmd = new SQLiteCommand(query, conn))
            {
                cmd.Parameters.AddWithValue("@chefID", chefID);
                cmd.Parameters.AddWithValue("@itemName", itemName);
                cmd.Parameters.AddWithValue("@expirationDate", expirationDate);
                object result = cmd.ExecuteScalar();
                return result != null ? Convert.ToInt32(result) : 0;
            }
        }

        // modify threshold of an item
        static void ModifyThreshold(SQLiteConnection conn, string chefID, List<(string itemName, string expirationDate)> items)
        {
            // Prompt the user to enter the number of the item they want to set the threshold for
            int itemIndex;
            do
            {
                Console.WriteLine("Enter the number of the item you want to set the threshold for:");
            } while (!int.TryParse(Console.ReadLine().Trim(), out itemIndex) || itemIndex < 1 || itemIndex > items.Count);

            var itemToModify = items[itemIndex - 1];

            // Prompt the user to enter the new threshold for the item
            int newThreshold;
            do
            {
                Console.WriteLine("Enter the new threshold (1 or higher):");
            } while (!IsValidThreshold(Console.ReadLine().Trim(), out newThreshold));

            // Update the threshold of the selected item in the database
            string query = "UPDATE FridgeItems SET threshold = @newThreshold WHERE chefID = @chefID AND itemName = @itemName AND expirationDate = @expirationDate";
            using (SQLiteCommand cmdUpdate = new SQLiteCommand(query, conn))
            {
                cmdUpdate.Parameters.AddWithValue("@newThreshold", newThreshold);
                cmdUpdate.Parameters.AddWithValue("@chefID", chefID);
                cmdUpdate.Parameters.AddWithValue("@itemName", itemToModify.itemName);
                cmdUpdate.Parameters.AddWithValue("@expirationDate", itemToModify.expirationDate);
                cmdUpdate.ExecuteNonQuery();
            }

            Console.WriteLine("Threshold updated successfully.");
        }

        // checks if the threshold entered is valid
        static bool IsValidThreshold(string input, out int threshold)
        {
            if (int.TryParse(input, out threshold) && threshold >= 1)
            {
                return true;
            }

            Console.WriteLine("Invalid threshold. Please enter a number 1 or higher.");
            return false;
        }

        // generates a notification for the logged in chef if an item in the fridge for that chef has itemQuantity < threshold
        public void CheckThresholds(SQLiteConnection connection)
        {
            string query = "SELECT itemName, expirationDate, itemQuantity, threshold FROM FridgeItems WHERE chefID = @chefID";
            List<(string itemName, string expirationDate, int itemQuantity, int threshold)> items = new List<(string itemName, string expirationDate, int itemQuantity, int threshold)>();

            using (SQLiteCommand cmd = new SQLiteCommand(query, connection))
            {
                cmd.Parameters.AddWithValue("@chefID", ChefID);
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
                    using (SQLiteCommand cmdInsert = new SQLiteCommand(insertQuery, connection))
                    {
                        cmdInsert.Parameters.AddWithValue("@dateOfNotification", DateTime.Now.ToString("yyyy-MM-dd"));
                        cmdInsert.Parameters.AddWithValue("@notificationMessage", notificationMessage);
                        cmdInsert.Parameters.AddWithValue("@chefID", ChefID);
                        cmdInsert.ExecuteNonQuery();
                    }
                }
            }
        }

        // Chef set time period for health document method
        public void SetupHealthDocument(SQLiteConnection connection)
        {
            using (var command = new SQLiteCommand(connection))
            {
                // Check if the chef has an existing health document setup
                command.CommandText = "SELECT startDate, endDate FROM HealthDocSetup WHERE chefID = @chefID";
                command.Parameters.AddWithValue("@chefID", ChefID);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        string existingStartDate = reader.GetString(0);
                        string existingEndDate = reader.GetString(1);

                        Console.WriteLine($"You already have a health document setup with start date {existingStartDate} and end date {existingEndDate}.");

                        string choice;
                        do
                        {
                            Console.WriteLine("Do you want to overwrite this? Enter 1 for yes or 2 for no:");
                            choice = Console.ReadLine();
                        }
                        while (choice != "1" && choice != "2");

                        if (choice == "2")
                        {
                            Console.WriteLine("Returning to chef menu.");
                            return;
                        }
                        else if (choice == "1")
                        {
                            // Close the reader before executing further commands
                            reader.Close();

                            // Delete existing rows in HealthDocSetup and HealthDocReport
                            command.CommandText = "DELETE FROM HealthDocSetup WHERE chefID = @chefID";
                            command.ExecuteNonQuery();

                            command.CommandText = "DELETE FROM HealthDocReport WHERE chefID = @chefID";
                            command.ExecuteNonQuery();

                            Console.WriteLine("Existing health document setup deleted.");
                        }
                    }
                    else
                    {
                        reader.Close(); // Close reader if no records found
                    }
                }

                // Get new start date and end date from the user
                string newStartDate;
                string newEndDate;

                while (true)
                {
                    Console.WriteLine("Enter a start date (yyyy-MM-dd) which has to be today or later:");
                    newStartDate = Console.ReadLine();

                    if (!IsValidDate(newStartDate) || DateTime.Parse(newStartDate) < DateTime.Today)
                    {
                        Console.WriteLine("Invalid start date. Please enter a valid date that is today or later.");
                        continue;
                    }

                    Console.WriteLine("Enter an end date (yyyy-MM-dd) which has to be after the start date:");
                    newEndDate = Console.ReadLine();

                    if (!IsValidDate(newEndDate) || DateTime.Parse(newEndDate) <= DateTime.Parse(newStartDate))
                    {
                        Console.WriteLine("Invalid end date. Please enter a valid date that is after the start date.");
                        continue;
                    }

                    break;
                }

                // Insert new row into HealthDocSetup
                command.CommandText = "INSERT INTO HealthDocSetup (chefID, startDate, endDate) VALUES (@chefID, @startDate, @endDate)";
                command.Parameters.AddWithValue("@startDate", newStartDate);
                command.Parameters.AddWithValue("@endDate", newEndDate);
                command.ExecuteNonQuery();

                Console.WriteLine("New health document setup created successfully.");

                // Insert a notification
                string currentDate = DateTime.Now.ToString("yyyy-MM-dd");
                string notificationMessage = $"Health document setup with start date: {newStartDate} and end date: {newEndDate} on {currentDate}";

                command.CommandText = "INSERT INTO Notifications (dateOfNotification, notificationMessage, chefID) VALUES (@dateOfNotification, @notificationMessage, @chefID)";
                command.Parameters.AddWithValue("@dateOfNotification", currentDate);
                command.Parameters.AddWithValue("@notificationMessage", notificationMessage);
                command.ExecuteNonQuery();
            }
        }

        // When the chef logs in, update the health document report if needed
        public void CheckHealthDoc(SQLiteConnection connection)
        {
            using (var command = new SQLiteCommand(connection))
            {
                // Step 1: Check if there is a row in HealthDocSetup for the logged-in chef
                command.CommandText = "SELECT healthDocID, startDate, endDate FROM HealthDocSetup WHERE chefID = @chefID";
                command.Parameters.AddWithValue("@chefID", ChefID);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        int healthDocID = reader.GetInt32(0);
                        string startDate = reader.GetString(1);
                        string endDate = reader.GetString(2);

                        DateTime currentDate = DateTime.Today;
                        DateTime start = DateTime.Parse(startDate);
                        DateTime end = DateTime.Parse(endDate);

                        // Step 2: Check if current date is between startDate and endDate
                        if (currentDate > end)
                        {
                            // Step 3: Insert a notification if the current date is after endDate
                            string notificationMessage = $"Health document with start date: {startDate} and end date: {endDate} ready to export";
                            InsertNotification(connection, notificationMessage);
                        }
                        else if (currentDate >= start && currentDate <= end)
                        {
                            // Step 4: Check FridgeItems for expired items and insert into HealthDocReport
                            InsertExpiredItemsIntoHealthDocReport(connection, healthDocID);
                        }
                    }
                }
            }
        }

        private void InsertNotification(SQLiteConnection connection, string notificationMessage)
        {
            using (var command = new SQLiteCommand(connection))
            {
                command.CommandText = "INSERT INTO Notifications (dateOfNotification, notificationMessage, chefID) VALUES (@dateOfNotification, @notificationMessage, @chefID)";
                command.Parameters.AddWithValue("@dateOfNotification", DateTime.Now.ToString("yyyy-MM-dd"));
                command.Parameters.AddWithValue("@notificationMessage", notificationMessage);
                command.Parameters.AddWithValue("@chefID", ChefID);
                command.ExecuteNonQuery();

                Console.WriteLine("Notification created successfully.");
            }
        }

        private void InsertExpiredItemsIntoHealthDocReport(SQLiteConnection connection, int healthDocID)
        {
            using (var command = new SQLiteCommand(connection))
            {
                // Modify the query to also check hasBeenAddedToHealthDocument
                command.CommandText = "SELECT itemName, itemQuantity, expirationDate FROM FridgeItems WHERE chefID = @chefID AND expirationDate < @currentDate AND hasBeenAddedToHealthDocument = 1";
                command.Parameters.AddWithValue("@chefID", ChefID);
                command.Parameters.AddWithValue("@currentDate", DateTime.Today.ToString("yyyy-MM-dd"));

                using (var reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        string itemName = reader.GetString(0);
                        int itemQuantity = reader.GetInt32(1);
                        string expirationDate = reader.GetString(2);

                        // Insert each expired item into HealthDocReport
                        InsertHealthDocReport(connection, healthDocID, itemName, itemQuantity, expirationDate);

                        // After inserting into HealthDocReport, update hasBeenAddedToHealthDocument to 2
                        UpdateFridgeItemStatus(connection, itemName, expirationDate);
                    }
                }
            }
        }

        private void InsertHealthDocReport(SQLiteConnection connection, int healthDocID, string itemName, int itemQuantity, string expirationDate)
        {
            using (var command = new SQLiteCommand(connection))
            {
                command.CommandText = "INSERT INTO HealthDocReport (healthDocID, chefID, itemName, quantity, expirationDate) VALUES (@healthDocID, @chefID, @itemName, @quantity, @expirationDate)";
                command.Parameters.AddWithValue("@healthDocID", healthDocID);
                command.Parameters.AddWithValue("@chefID", ChefID);
                command.Parameters.AddWithValue("@itemName", itemName);
                command.Parameters.AddWithValue("@quantity", itemQuantity);
                command.Parameters.AddWithValue("@expirationDate", expirationDate);
                command.ExecuteNonQuery();

                Console.WriteLine($"Inserted expired item '{itemName}' into HealthDocReport.");
            }
        }

        private void UpdateFridgeItemStatus(SQLiteConnection connection, string itemName, string expirationDate)
        {
            using (var command = new SQLiteCommand(connection))
            {
                command.CommandText = "UPDATE FridgeItems SET hasBeenAddedToHealthDocument = 2 WHERE itemName = @itemName AND expirationDate = @expirationDate AND chefID = @chefID";
                command.Parameters.AddWithValue("@itemName", itemName);
                command.Parameters.AddWithValue("@expirationDate", expirationDate);
                command.Parameters.AddWithValue("@chefID", ChefID);
                command.ExecuteNonQuery();

                Console.WriteLine($"Updated hasBeenAddedToHealthDocument for item '{itemName}' to 2.");
            }
        }

        // Chef export health document method
        public void ExportHealthDocument(SQLiteConnection connection)
        {
            using (var command = new SQLiteCommand(connection))
            {
                // Step 1: Check if the chef has an existing health document setup
                command.CommandText = "SELECT healthDocID, startDate, endDate FROM HealthDocSetup WHERE chefID = @chefID";
                command.Parameters.AddWithValue("@chefID", ChefID);

                using (var reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        // Get the healthDocID, startDate, and endDate
                        int healthDocID = reader.GetInt32(0);
                        string startDate = reader.GetString(1);
                        string endDate = reader.GetString(2);

                        DateTime currentDate = DateTime.Today;
                        DateTime start = DateTime.Parse(startDate);
                        DateTime end = DateTime.Parse(endDate);

                        // Step 2: Check if the current date is before the start date
                        if (currentDate < start)
                        {
                            Console.WriteLine($"Health document cannot be exported as the current date is before the start date of the health document: {startDate}");
                            return;
                        }

                        // Step 3: If the current date is within the range or after the end date, prompt the user for confirmation
                        if (currentDate <= end)
                        {
                            Console.WriteLine($"The health document with start date: {startDate} and end date: {endDate} is not finished yet.");
                            Console.WriteLine("Exporting now means you have to setup another health document.");

                            string choice;
                            do
                            {
                                Console.WriteLine("Do you want to continue? Enter 1 for yes or 2 for no:");
                                choice = Console.ReadLine();
                            }
                            while (choice != "1" && choice != "2");

                            if (choice == "2")
                            {
                                Console.WriteLine("Returning to the menu.");
                                return; // User chose not to continue
                            }
                        }

                        // Step 4: If the current date is after the end date or the user chooses to continue, export the data

                        // Create or overwrite a text file to export the order details
                        string binDirectory = Directory.GetCurrentDirectory();
                        string projectDirectory = Directory.GetParent(Directory.GetParent(Directory.GetParent(Directory.GetParent(Directory.GetParent(binDirectory).FullName).FullName).FullName).FullName).FullName;
                        string exportedHealthDocPath = Path.Combine(projectDirectory, "ExportedHealthReport");

                        string filePath = Path.Combine(exportedHealthDocPath, $"{ChefID}_exported_report_{healthDocID}.txt");

                        using (var exportFile = new StreamWriter(filePath))
                        {
                            // Write health document details to the file
                            exportFile.WriteLine($"Health Document Report for Chef: {ChefID}");
                            exportFile.WriteLine($"HealthDocID: {healthDocID}");
                            exportFile.WriteLine($"Start Date: {startDate}");
                            exportFile.WriteLine($"End Date: {endDate}");
                            exportFile.WriteLine($"Exported on: {currentDate.ToString("yyyy-MM-dd")}");
                            exportFile.WriteLine("\nReport Items:");

                            // Step 5: Get the rows from HealthDocReport for the given healthDocID and chefID
                            using (var reportCommand = new SQLiteCommand(connection)) // Use a new command for the second query
                            {
                                reportCommand.CommandText = "SELECT itemName, quantity, expirationDate FROM HealthDocReport WHERE healthDocID = @healthDocID AND chefID = @chefID";
                                reportCommand.Parameters.AddWithValue("@healthDocID", healthDocID);
                                reportCommand.Parameters.AddWithValue("@chefID", ChefID);

                                using (var reportReader = reportCommand.ExecuteReader())
                                {
                                    while (reportReader.Read())
                                    {
                                        string itemName = reportReader.GetString(0);
                                        int quantity = reportReader.GetInt32(1);
                                        string expirationDate = reportReader.GetString(2);

                                        exportFile.WriteLine($"Item: {itemName}, Quantity: {quantity}, Expiration Date: {expirationDate}");
                                    }
                                }
                            }
                        }

                        Console.WriteLine($"Health document exported to {filePath}");

                        // Step 6: Use a new command for deletion and notification (to avoid conflicts with active DataReader)
                        using (var deleteCommand = new SQLiteCommand(connection))
                        {
                            // Add the chefID parameter
                            deleteCommand.Parameters.AddWithValue("@chefID", ChefID);

                            // Delete the rows from HealthDocSetup and HealthDocReport tables for the chefID
                            deleteCommand.CommandText = "DELETE FROM HealthDocSetup WHERE chefID = @chefID";
                            deleteCommand.ExecuteNonQuery();

                            deleteCommand.CommandText = "DELETE FROM HealthDocReport WHERE chefID = @chefID";
                            deleteCommand.ExecuteNonQuery();

                            // Step 7: Insert a notification about the export event
                            string currentDateStr = DateTime.Now.ToString("yyyy-MM-dd");
                            string notificationMessage = $"Health document with start date: {startDate} and end date: {endDate} exported on {currentDateStr}";

                            deleteCommand.CommandText = "INSERT INTO Notifications (dateOfNotification, notificationMessage, chefID) VALUES (@dateOfNotification, @notificationMessage, @chefID)";
                            deleteCommand.Parameters.AddWithValue("@dateOfNotification", currentDateStr);
                            deleteCommand.Parameters.AddWithValue("@notificationMessage", notificationMessage);
                            deleteCommand.ExecuteNonQuery();

                            Console.WriteLine("Notification about export inserted into Notifications table.");
                        }
                    }
                    else
                    {
                        Console.WriteLine("No health document setup found for the current chef.");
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

        // check the address to make sure its valid
        static bool IsValidPostcode(string address)
        {
            if (string.IsNullOrEmpty(address))
            {
                Console.WriteLine("Error: Restaurant address cannot be empty. Please try again.");
                return false;
            }

            // Regex pattern for UK postcode formats
            string postcodePattern = @"^(?:[A-Z]{1,2}[0-9][A-Z0-9]?|[A-Z][0-9][A-Z]|[A-Z]{2}[0-9]{1,2}) [0-9][A-Z]{2}$";

            if (!Regex.IsMatch(address, postcodePattern))
            {
                Console.WriteLine("Error: Invalid restaurant address format. Please follow the format AA9A 9AA / A9A 9AA / A9 9AA / A99 9AA / AA9 9AA / AA99 9AA.");
                return false;
            }

            return true;
        }



    } 
}