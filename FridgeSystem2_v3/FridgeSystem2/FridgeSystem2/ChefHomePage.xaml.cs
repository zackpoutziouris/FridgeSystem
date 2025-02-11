using FridgeSystem2.Models;
using SQLite;
using System;
using System.Linq;
using Microsoft.Maui.Graphics;


namespace FridgeSystem2;

public partial class ChefHomePage : ContentPage
{
    private string loggedInChefID;

    public ChefHomePage(string chefID)
    {
        InitializeComponent();
        this.loggedInChefID = chefID;
        PerformHealthCheck();
    }

    // Override OnAppearing to ensure SetViewNotificationsButtonColor is called after the page is rendered
    protected override void OnAppearing()
    {
        base.OnAppearing();
        SetViewNotificationsButtonColor(); // Ensure it's called after the page is rendered
    }

    private void PerformHealthCheck()
    {
        // Open the SQLite connection
        using (var db = new SQLiteConnection(AppDatabase.DbPath))
        {
            // Call the CheckHealthDoc method when the page is loaded
            CheckHealthDoc(db);
        }
    }

    private void SetViewNotificationsButtonColor()
    {
        // Find the button by its name in the XAML
        var viewNotificationsButton = this.FindByName<Button>("ViewNotificationsButton");

        // Check if the button is found
        if (viewNotificationsButton != null)
        {
            using (var db = new SQLiteConnection(AppDatabase.DbPath))
            {
                // Query the Notifications table for the current chefID
                var notifications = db.Table<Notifications>()
                                      .Where(n => n.ChefID == loggedInChefID)
                                      .ToList();

                // Set the button's background color based on whether there are notifications
                if (notifications.Any())
                {
                    viewNotificationsButton.BackgroundColor = Microsoft.Maui.Graphics.Color.FromArgb("#FF0000");  // Red if there are notifications
                }
                else
                {
                    viewNotificationsButton.BackgroundColor = Microsoft.Maui.Graphics.Color.FromArgb("#0000FF"); // Blue if there are no notifications
                }
            }
        }
        else
        {
            Console.WriteLine("ViewNotificationsButton not found");
        }
    }



    public void CheckHealthDoc(SQLiteConnection db)
    {
        // Step 1: Check if there is a row in HealthDocSetup for the logged-in chef using raw SQL
        var healthDoc = db.Query<HealthDocSetup>("SELECT healthDocID, startDate, endDate FROM HealthDocSetup WHERE chefID = ?", loggedInChefID).FirstOrDefault();

        if (healthDoc != null)
        {
            DateTime currentDate = DateTime.Today;
            DateTime start = ParseDate(healthDoc.StartDate);
            DateTime end = ParseDate(healthDoc.EndDate);

            // Step 2: Check if current date is between startDate and endDate
            if (currentDate > end)
            {
                // Step 3: Insert a notification if the current date is after endDate
                string notificationMessage = $"Health document with start date: {start.ToString("yyyy-MM-dd")} and end date: {end.ToString("yyyy-MM-dd")} ready to export";
                InsertNotification(db, notificationMessage);
            }
            else if (currentDate >= start && currentDate <= end)
            {
                // Step 4: Check FridgeItems for expired items and insert into HealthDocReport
                InsertExpiredItemsIntoHealthDocReport(db, healthDoc.HealthDocID);
            }
        }
    }

    private void InsertNotification(SQLiteConnection db, string notificationMessage)
    {
        // Insert notification using SQL text
        db.Execute("INSERT INTO Notifications (dateOfNotification, notificationMessage, chefID) VALUES (?, ?, ?)",
                   DateTime.Now.ToString("yyyy-MM-dd"), notificationMessage, loggedInChefID);
    }

    private void InsertExpiredItemsIntoHealthDocReport(SQLiteConnection db, int healthDocID)
    {
        // Step 4: Query FridgeItems for expired items and insert them into HealthDocReport using raw SQL
        var expiredItems = db.Query<FridgeItems>("SELECT itemName, itemQuantity, expirationDate FROM FridgeItems WHERE chefID = ? AND expirationDate < ? AND hasBeenAddedToHealthDocument = 1",
                                                 loggedInChefID, DateTime.Today.ToString("yyyy-MM-dd"));

        foreach (var item in expiredItems)
        {
            // Insert each expired item into HealthDocReport
            InsertHealthDocReport(db, healthDocID, item.ItemName, item.ItemQuantity, item.ExpirationDate);

            // After inserting into HealthDocReport, update hasBeenAddedToHealthDocument to 2
            UpdateFridgeItemStatus(db, item.ItemName, item.ExpirationDate);
        }
    }

    private void InsertHealthDocReport(SQLiteConnection db, int healthDocID, string itemName, int itemQuantity, string expirationDate)
    {
        // Insert into HealthDocReport using SQL text
        db.Execute("INSERT INTO HealthDocReport (healthDocID, chefID, itemName, quantity, expirationDate) VALUES (?, ?, ?, ?, ?)",
                   healthDocID, loggedInChefID, itemName, itemQuantity, expirationDate);
    }

    private void UpdateFridgeItemStatus(SQLiteConnection db, string itemName, string expirationDate)
    {
        // Update FridgeItems using SQL text
        db.Execute("UPDATE FridgeItems SET hasBeenAddedToHealthDocument = 2 WHERE itemName = ? AND expirationDate = ? AND chefID = ?",
                   itemName, expirationDate, loggedInChefID);
    }

    // Utility method to parse date from string
    private DateTime ParseDate(string dateString)
    {
        // Try to parse with the expected format 'yyyy-MM-dd'
        DateTime parsedDate;
        if (DateTime.TryParseExact(dateString, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out parsedDate))
        {
            return parsedDate;
        }
        else
        {
            // Return a default date (e.g., 0001-01-01) if parsing fails
            return DateTime.MinValue;
        }
    }

    private async void OnCreateBuyOrderClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ChefCreateBuyOrder(loggedInChefID));
    }

    private async void OnViewActiveBuyOrdersClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ChefViewActiveBuyOrders(loggedInChefID));
    }

    private async void OnDeleteActiveBuyOrderClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ChefDeleteActiveBuyOrder(loggedInChefID));
    }

    private async void OnViewCompletedBuyOrdersClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ChefViewCompletedBuyOrders(loggedInChefID));
    }

    private async void OnExportActiveBuyOrderClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ChefExportActiveBuyOrder(loggedInChefID));
    }

    private async void OnChangeRestaurantAddressClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ChefChangeRestaurantAddress(loggedInChefID));
    }

    private async void OnChangePasswordClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ChefVerifyUser(loggedInChefID));
    }

    private async void OnViewNotificationsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ChefViewNotifications(loggedInChefID));
    }

    // Navigate back to ChefLoginPage when "Log Out" is clicked
    private async void OnLogOutClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ChefLoginPage());
    }

}