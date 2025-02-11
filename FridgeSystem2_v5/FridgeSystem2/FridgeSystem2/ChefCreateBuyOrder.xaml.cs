using SQLite;
using System;
using System.Linq;
using FridgeSystem2.Models;

namespace FridgeSystem2;

public partial class ChefCreateBuyOrder : ContentPage
{
    private string loggedInChefID;

    public ChefCreateBuyOrder(string chefID)
    {
        InitializeComponent();
        this.loggedInChefID = chefID;
    }

    // Handle the "Create Buy Order" button click
    private async void OnCreateBuyOrderClicked(object sender, EventArgs e)
    {
        string supplierName = supplierNameEntry.Text?.Trim();  // Get the supplier name input
        if (string.IsNullOrEmpty(supplierName))
        {
            // Display an error message if supplier name is empty
            messageLabel.Text = "Please enter a valid supplier name.";
            return;
        }

        try
        {
            // Open the SQLite connection
            using (var db = new SQLiteConnection(AppDatabase.DbPath))
            {
                // Get restaurant address from the Chef table
                var chef = db.Table<Chef>().FirstOrDefault(x => x.ChefID == loggedInChefID);
                if (chef == null)
                {
                    messageLabel.Text = "Chef not found!";
                    return;
                }

                string restaurantAddress = chef.RestaurantAddress;

                // Generate a unique 9-digit random number for the ActiveBuyOrderID
                int activeBuyOrderID = GenerateUniqueActiveBuyOrderID(db);

                // Create the new buy order
                var newOrder = new ActiveBuyOrders
                {
                    ActiveBuyOrderID = activeBuyOrderID,
                    ChefID = loggedInChefID,
                    OrderDate = DateTime.Today.ToString("yyyy-MM-dd"),  // Format the date as a string
                    SupplierName = supplierName,
                    RestaurantAddress = restaurantAddress
                };

                // Insert the new order into the database
                db.Insert(newOrder);

                // Display a success message (popup)
                await DisplayAlert("Success", $"Buy order with ID: {activeBuyOrderID} created", "OK");

                // Navigate to the next page (ChefCreateBuyOrderInsertItems) and pass the necessary data
                await Navigation.PushAsync(new ChefCreateBuyOrderInsertItems(loggedInChefID, activeBuyOrderID));
            }
        }
        catch (Exception ex)
        {
            // Display an error message if something goes wrong
            messageLabel.Text = "Error: " + ex.Message;
        }
    }

    // Method to generate a unique 9-digit ActiveBuyOrderID
    private int GenerateUniqueActiveBuyOrderID(SQLiteConnection db)
    {
        Random random = new Random();
        int activeBuyOrderID;

        // Try generating a unique ID until it's not found in either ActiveBuyOrders or CompletedBuyOrders
        do
        {
            activeBuyOrderID = random.Next(100000000, 999999999);  // Generate a random 9-digit number

        } while (IsBuyOrderIDExists(db, activeBuyOrderID));  // Keep generating until a unique ID is found

        return activeBuyOrderID;
    }

    // Check if the ActiveBuyOrderID exists in either ActiveBuyOrders or CompletedBuyOrders
    private bool IsBuyOrderIDExists(SQLiteConnection db, int activeBuyOrderID)
    {
        // Check ActiveBuyOrders table for the activeBuyOrderID
        bool existsInActive = db.Table<ActiveBuyOrders>().Any(x => x.ActiveBuyOrderID == activeBuyOrderID);

        // Check CompletedBuyOrders table for the activeBuyOrderID
        bool existsInCompleted = db.Table<CompletedBuyOrders>().Any(x => x.CompletedBuyOrderID == activeBuyOrderID);

        // Return true if found in either table, otherwise false
        return existsInActive || existsInCompleted;
    }

    // Handle the "Back" button click to navigate to ChefHomePage
    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
