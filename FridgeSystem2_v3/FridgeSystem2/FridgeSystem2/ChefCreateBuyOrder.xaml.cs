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

                // Create the new buy order
                var newOrder = new ActiveBuyOrders
                {
                    ChefID = loggedInChefID,
                    OrderDate = DateTime.Today.ToString("yyyy-MM-dd"),  // Format the date as a string
                    SupplierName = supplierName,
                    RestaurantAddress = restaurantAddress
                };

                // Insert the new order into the database
                db.Insert(newOrder);

                // Get the newly created ActiveBuyOrderID (auto-incremented)
                int newActiveBuyOrderID = newOrder.ActiveBuyOrderID;

                // Display a success message
                messageLabel.Text = "Buy order created successfully!";

                // Navigate to the next page (ChefCreateBuyOrderInsertItems) and pass the necessary data
                await Navigation.PushAsync(new ChefCreateBuyOrderInsertItems(loggedInChefID, newActiveBuyOrderID));
            }
        }
        catch (Exception ex)
        {
            // Display an error message if something goes wrong
            messageLabel.Text = "Error: " + ex.Message;
        }
    }

    // Handle the "Back" button click to navigate to ChefHomePage
    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
