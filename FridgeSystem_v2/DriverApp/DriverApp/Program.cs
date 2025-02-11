using System;
using System.Data;
using System.Data.SQLite;
using System.IO;

namespace DriverApp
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
                    Console.WriteLine("Do you want to log in as a driver, create a new driver account or close the program?");
                    Console.WriteLine("1. Log in as a driver");
                    Console.WriteLine("2. Create a new driver account");
                    Console.WriteLine("3. Close the program");
                    Console.Write("Enter your choice (1, 2 or 3): ");
                    string choice = Console.ReadLine();

                    if (choice == "1")
                    {
                        Driver driver = DriverLogin(connection);
                        if (driver != null)
                        {
                            while (true)
                            {
                                Console.WriteLine("Menu:");
                                Console.WriteLine("1. Send a OTP request");
                                Console.WriteLine("2. View accepted OTP requests");
                                Console.WriteLine("3. Change driver password");
                                Console.WriteLine("4. Log out");
                                Console.Write("Enter your choice: ");
                                string menuChoice = Console.ReadLine();

                                if (menuChoice == "1")
                                {
                                    driver.SendOTPrequest(connection);
                                }
                                else if (menuChoice == "2")
                                {
                                    driver.ViewAcceptedOTPrequests(connection);
                                }
                                else if (menuChoice == "3")
                                {
                                    driver.ChangePassword(connection);
                                }
                                else if (menuChoice == "4")
                                {
                                    Console.WriteLine("Logging out...\n");
                                    break; // Exit the inner while loop to log out
                                }
                                else
                                {
                                    Console.WriteLine("Invalid choice. Please enter 1, 2, 3, or 4.\n");
                                }
                            }
                        }
                    } 
                    else if (choice == "2") // Create new driver account
                    {
                        CreateNewDriver(connection);
                    } 
                    else if (choice == "3")
                    {
                        Console.WriteLine("Program closed.");
                        return; // Exit the program
                    } 
                    else
                    {
                        Console.WriteLine("Invalid choice. Please enter 1, 2 or 3.\n");
                    }
                }
            }
        }

        // create new driver account function
        static void CreateNewDriver(SQLiteConnection connection)
        {
            // Get the last driver ID from the Driver table to determine the next ID
            string query = "SELECT driverID FROM Driver ORDER BY driverID DESC LIMIT 1";
            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                var lastDriverID = command.ExecuteScalar();
                int nextDriverID = 1; // Default to driver1 if no drivers exist

                if (lastDriverID != null)
                {
                    // Extract the number part from the last driverID (e.g., driver1, driver2, ...)
                    string lastDriverIDStr = lastDriverID.ToString();
                    if (lastDriverIDStr.StartsWith("driver"))
                    {
                        string numberPart = lastDriverIDStr.Substring(6); // Get the number part after "driver"
                        if (int.TryParse(numberPart, out nextDriverID))
                        {
                            nextDriverID++; // Increment the number for the next driver ID
                        }
                    }
                }

                // Generate the new driverID, e.g., driver1, driver2, ...
                string newDriverID = $"driver{nextDriverID}";

                // Prompt the chef for the driver's full name
                string driverFullName;
                do
                {
                    Console.Write("Enter driver's full name (letters only): ");
                    driverFullName = Console.ReadLine();

                    // Check if the full name contains only letters and spaces
                    if (string.IsNullOrWhiteSpace(driverFullName) || !System.Text.RegularExpressions.Regex.IsMatch(driverFullName, @"^[A-Za-z\s]+$"))
                    {
                        Console.WriteLine("Driver's full name can only contain letters and spaces. Please try again.");
                    }
                } while (string.IsNullOrWhiteSpace(driverFullName) || !System.Text.RegularExpressions.Regex.IsMatch(driverFullName, @"^[A-Za-z\s]+$")); // Repeat until valid input

                // Prompt the chef for the driver's password
                string driverPassword;
                do
                {
                    Console.Write("Enter driver's password: ");
                    driverPassword = Console.ReadLine();
                    if (string.IsNullOrWhiteSpace(driverPassword))
                    {
                        Console.WriteLine("Password cannot be empty. Please try again.");
                    }
                } while (string.IsNullOrWhiteSpace(driverPassword)); // Repeat until non-empty input

                // Insert the new driver into the Driver table
                string insertDriverQuery = "INSERT INTO Driver (driverID, driverFullName, driverPass) VALUES (@driverID, @driverFullName, @driverPass)";
                using (SQLiteCommand insertCommand = new SQLiteCommand(insertDriverQuery, connection))
                {
                    insertCommand.Parameters.AddWithValue("@driverID", newDriverID);
                    insertCommand.Parameters.AddWithValue("@driverFullName", driverFullName);
                    insertCommand.Parameters.AddWithValue("@driverPass", driverPassword);

                    try
                    {
                        insertCommand.ExecuteNonQuery();
                        Console.WriteLine($"New driver added with ID: {newDriverID}");  // Display the generated driver ID
                    }
                    catch (Exception ex)
                    {
                        Console.WriteLine($"Error adding new driver: {ex.Message}");
                    }
                }
            }
        }

        // driver login fucntion
        static Driver DriverLogin(SQLiteConnection connection)
        {
            // Prompt user for username and password
            Console.Write("Enter driver ID: ");
            string inputUsername = Console.ReadLine();

            Console.Write("Enter password: ");
            string inputPassword = Console.ReadLine();

            // Query the database to find the driver with the entered username
            string query = "SELECT driverID, driverPass, driverFullName FROM Driver WHERE driverID = @username";
            using (SQLiteCommand command = new SQLiteCommand(query, connection))
            {
                command.Parameters.AddWithValue("@username", inputUsername);
                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    if (reader.Read())
                    {
                        // Retrieve the stored password and full name for the given username
                        string storedPassword = reader["driverPass"].ToString();
                        string storedFullName = reader["driverFullName"].ToString();
                        // Check credentials
                        if (storedPassword == inputPassword)
                        {
                            Console.WriteLine("Successfully logged in.\n");
                            return new Driver(inputUsername, storedPassword, storedFullName);
                        }
                        else
                        {
                            Console.WriteLine("Invalid password. Please try again.\n");
                            return null;
                        }
                    }
                    else
                    {
                        Console.WriteLine("Driver ID not found. Please try again.\n");
                        return null;
                    }
                }
            }
        }
    }

    // driver class
    class Driver
    {
        public string DriverID { get; }
        public string DriverPass { get; }
        public string DriverFullName { get; }

        public Driver(string driverID, string driverPass, string driverFullName)
        {
            DriverID = driverID;
            DriverPass = driverPass;
            DriverFullName = driverFullName;
        }

        // driver send an OTP request method
        public void SendOTPrequest(SQLiteConnection connection)
        {
            // Step 1: Prompt the driver for chefID
            Console.Write("Enter fridgeID provided by supplier: ");
            string inputChefID = Console.ReadLine();

            // Step 2: Check if the chefID exists in the Chef table
            string checkChefQuery = "SELECT COUNT(*) FROM Chef WHERE chefID = @chefID";
            using (SQLiteCommand checkChefCommand = new SQLiteCommand(checkChefQuery, connection))
            {
                checkChefCommand.Parameters.AddWithValue("@chefID", inputChefID);
                int chefExists = Convert.ToInt32(checkChefCommand.ExecuteScalar());

                if (chefExists == 0)
                {
                    Console.WriteLine("Error: chefID does not exist.");
                    return;  // Exit if chefID doesn't exist
                }
            }

            // Step 3: Prompt the driver for activeBuyOrderID
            Console.Write("Enter activeBuyOrderID provided by supplier: ");
            string inputActiveBuyOrderID = Console.ReadLine();

            // Step 4: Check if the activeBuyOrderID exists for the given chefID in the ActiveBuyOrders table
            string checkOrderQuery = "SELECT COUNT(*) FROM ActiveBuyOrders WHERE activeBuyOrderID = @activeBuyOrderID AND chefID = @chefID";
            using (SQLiteCommand checkOrderCommand = new SQLiteCommand(checkOrderQuery, connection))
            {
                checkOrderCommand.Parameters.AddWithValue("@activeBuyOrderID", inputActiveBuyOrderID);
                checkOrderCommand.Parameters.AddWithValue("@chefID", inputChefID);
                int orderExists = Convert.ToInt32(checkOrderCommand.ExecuteScalar());

                if (orderExists == 0)
                {
                    Console.WriteLine("Error: No active buy order found for this fridgeID with the provided activeBuyOrderID.");
                    return;  // Exit if the order doesn't exist
                }
            }

            // Step 5: Check if an OTP request already exists for the same driverID, chefID, and activeBuyOrderID
            string checkRequestQuery = "SELECT COUNT(*) FROM OTPRequests WHERE driverID = @driverID AND chefID = @chefID AND activeBuyOrderID = @activeBuyOrderID";
            using (SQLiteCommand checkRequestCommand = new SQLiteCommand(checkRequestQuery, connection))
            {
                checkRequestCommand.Parameters.AddWithValue("@driverID", DriverID);
                checkRequestCommand.Parameters.AddWithValue("@chefID", inputChefID);
                checkRequestCommand.Parameters.AddWithValue("@activeBuyOrderID", inputActiveBuyOrderID);
                int requestExists = Convert.ToInt32(checkRequestCommand.ExecuteScalar());

                if (requestExists > 0)
                {
                    Console.WriteLine("Error: A request has already been sent for this chef and buy order by you.");
                    return;  // Exit if a request already exists
                }
            }

            // Step 6: Insert a new row into the OTPRequests table
            string insertOTPRequestQuery = "INSERT INTO OTPRequests (chefID, driverID, driverFullName, accepted, activeBuyOrderID) " +
                                           "VALUES (@chefID, @driverID, @driverFullName, @accepted, @activeBuyOrderID)";
            using (SQLiteCommand insertCommand = new SQLiteCommand(insertOTPRequestQuery, connection))
            {
                insertCommand.Parameters.AddWithValue("@chefID", inputChefID);
                insertCommand.Parameters.AddWithValue("@driverID", DriverID);
                insertCommand.Parameters.AddWithValue("@driverFullName", DriverFullName);
                insertCommand.Parameters.AddWithValue("@accepted", 0);  // Default value is 0 (false)
                insertCommand.Parameters.AddWithValue("@activeBuyOrderID", inputActiveBuyOrderID);

                try
                {
                    insertCommand.ExecuteNonQuery();
                    Console.WriteLine("OTP request has been successfully created.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error creating OTP request: {ex.Message}");
                }
            }
        }

        // driver view accepted OTP requests method
        public void ViewAcceptedOTPrequests(SQLiteConnection connection)
        {
            // Step 1: Fetch all accepted OTP requests for this driverID
            string fetchRequestsQuery = "SELECT ottpRequestID, chefID, activeBuyOrderID FROM OTPRequests WHERE driverID = @driverID AND accepted = 1";
            List<(int, string, int)> requests = new List<(int, string, int)>();

            using (SQLiteCommand fetchRequestsCommand = new SQLiteCommand(fetchRequestsQuery, connection))
            {
                fetchRequestsCommand.Parameters.AddWithValue("@driverID", DriverID);
                using (SQLiteDataReader reader = fetchRequestsCommand.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        int ottpRequestID = reader.GetInt32(0);
                        string chefID = reader.GetString(1);
                        int activeBuyOrderID = reader.GetInt32(2);
                        requests.Add((ottpRequestID, chefID, activeBuyOrderID));
                    }
                }
            }

            // Step 2: Display the requests to the driver
            if (requests.Count == 0)
            {
                Console.WriteLine("No accepted OTP requests found.");
                return;
            }

            Console.WriteLine("Accepted OTP Requests:");
            for (int i = 0; i < requests.Count; i++)
            {
                var request = requests[i];
                Console.WriteLine($"{i + 1}. Request ID: {request.Item1}, Fridge ID: {request.Item2}, Active Buy Order ID: {request.Item3}");
            }
            Console.WriteLine($"{requests.Count + 1}. Return to previous menu");

            // Step 3: Prompt the driver to select a request to view or return to the previous menu
            Console.Write("Select the number of the request you want to view the OTP for or enter the number to return to the previous menu: ");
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

            // Step 4: Confirm the driver's choice and show the OTP
            var selectedRequest = requests[choice - 1];
            Console.WriteLine("Are you sure you want to view the OTP for this request (it will reset after 30 seconds have passed or if the program closes early and you won't be able to access this request again)? (yes/no)");
            string confirmation = Console.ReadLine().ToLower();

            if (confirmation == "yes")
            {
                // Fetch the OTP from the Chef table
                string fetchOTPQuery = "SELECT chefRearDoorOTP FROM Chef WHERE chefID = @chefID";
                int otp = 0;

                using (SQLiteCommand fetchOTPCommand = new SQLiteCommand(fetchOTPQuery, connection))
                {
                    fetchOTPCommand.Parameters.AddWithValue("@chefID", selectedRequest.Item2);
                    using (SQLiteDataReader reader = fetchOTPCommand.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            otp = reader.GetInt32(0);
                        }
                    }
                }

                // Display the OTP
                Console.WriteLine($"Chef Rear Door OTP: {otp}");
                Console.WriteLine("The rear door passcode will reset after 30 seconds.");

                // Disable input during the sleep period by using a cancellation flag
                bool otpResetAndDeleted = false;

                // Disable user input
                ConsoleKeyInfo keyInfo;
                bool inputBlocked = true;
                Task.Run(() =>
                {
                    while (inputBlocked)
                    {
                        if (Console.KeyAvailable)
                        {
                            keyInfo = Console.ReadKey(intercept: true); // Intercept key presses
                                                                        // Don't process any input
                        }
                        System.Threading.Thread.Sleep(100);
                    }
                });

                try
                {
                    // Wait for 30 seconds, blocking the thread and preventing further input
                    System.Threading.Thread.Sleep(30000);
                }
                catch (ThreadInterruptedException)
                {
                    otpResetAndDeleted = true;
                }
                finally
                {
                    // Allow input to be processed again
                    inputBlocked = false;

                    if (!otpResetAndDeleted)
                    {
                        // Reset OTP and delete the OTP request after 30 seconds
                        GenerateAndSetNewOTP(connection, selectedRequest.Item2);
                        DeleteOTPRequest(connection, selectedRequest.Item1);
                    }
                }
            }
            else
            {
                Console.WriteLine("Action cancelled. Returning to menu.");
            }
        }

        // function to delete OTTP request from OTTPrequest table once viewed by the driver
        private void DeleteOTPRequest(SQLiteConnection connection, int ottpRequestID)
        {
            // Delete the OTP request from the OTPRequests table
            string deleteRequestQuery = "DELETE FROM OTPRequests WHERE ottpRequestID = @ottpRequestID";
            using (SQLiteCommand deleteRequestCommand = new SQLiteCommand(deleteRequestQuery, connection))
            {
                deleteRequestCommand.Parameters.AddWithValue("@ottpRequestID", ottpRequestID);

                try
                {
                    deleteRequestCommand.ExecuteNonQuery();
                    Console.WriteLine("OTP request has been deleted.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error deleting the OTP request: {ex.Message}");
                }
            }
        }

        // function to generate a new OTP code for the Chef
        private void GenerateAndSetNewOTP(SQLiteConnection connection, string chefID)
        {
            // Generate a new random 8-digit OTP
            Random random = new Random();
            string newOtp = random.Next(10000000, 99999999).ToString();

            // Update the OTP in the Chef table
            string updateOTPQuery = "UPDATE Chef SET chefRearDoorOTP = @newOTP WHERE chefID = @chefID";
            using (SQLiteCommand updateOTPCommand = new SQLiteCommand(updateOTPQuery, connection))
            {
                updateOTPCommand.Parameters.AddWithValue("@newOTP", newOtp);
                updateOTPCommand.Parameters.AddWithValue("@chefID", chefID);

                try
                {
                    updateOTPCommand.ExecuteNonQuery();
                    Console.WriteLine("The rear door passcode has been reset.");
                }
                catch (Exception ex)
                {
                    Console.WriteLine($"Error resetting the rear door passcode: {ex.Message}");
                }
            }
        }

        // driver change password method
        public void ChangePassword(SQLiteConnection connection)
        {
            // Ask the driver if they want to change their password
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

                // Update the password in the Driver table for the currently logged-in driver
                string updateQuery = "UPDATE Driver SET driverPass = @newPassword WHERE driverID = @driverID";

                using (SQLiteCommand updateCommand = new SQLiteCommand(updateQuery, connection))
                {
                    updateCommand.Parameters.AddWithValue("@newPassword", newPassword);
                    updateCommand.Parameters.AddWithValue("@driverID", DriverID);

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



    }
}