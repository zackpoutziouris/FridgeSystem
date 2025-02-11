using FridgeSystem2.Models;
using SQLite;
using System;
using System.Linq;
using Microsoft.Maui.Graphics;
using System.Text;

#if ANDROID
using Android.Content;
using Android.Provider;
#endif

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

    private async void OnAcceptOTPRequestsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ChefAcceptOTP(loggedInChefID));
    }

    private async void OnDeleteOTPRequestsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ChefDeleteOTP(loggedInChefID));
    }

    private async void OnManageFridgeItemsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ChefManageFridgeItems(loggedInChefID));
    }

    private async void OnSetupHealthDocClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ChefSetupHealthDoc(loggedInChefID));
    }

    private async void OnExportHealthDocClicked(object sender, EventArgs e)
    {
        using (var db = new SQLiteConnection(AppDatabase.DbPath))
        {
            // Step 1: Check if HealthDocSetup exists for the current chef
            var healthDoc = db.Table<HealthDocSetup>()
                              .FirstOrDefault(hd => hd.ChefID == loggedInChefID);

            if (healthDoc == null)
            {
                await DisplayAlert("No Health Document", "No health document is currently setup for this account, cannot export health document.", "OK");
                return;
            }

            DateTime currentDate = DateTime.Today;
            DateTime start = ParseDate(healthDoc.StartDate);
            DateTime end = ParseDate(healthDoc.EndDate);

            // Step 2: Check if the current date is before the start date
            if (currentDate < start)
            {
                await DisplayAlert("Invalid Date", "Current date is before the start date of the health document, cannot export health document.", "OK");
                return;
            }

            // Step 3: Check if the current date is within the document period
            if (currentDate >= start && currentDate <= end)
            {
                bool proceed = await DisplayAlert("Warning",
                    $"The health document with start date: {start.ToString("yyyy-MM-dd")} and end date: {end.ToString("yyyy-MM-dd")} is not finished yet. Exporting now will mean you need to setup a new health document. Do you want to proceed?",
                    "Yes", "No");

                if (!proceed)
                {
                    return; // Abort export
                }
            }

            // Step 4: Create the export content
            StringBuilder exportContent = new StringBuilder();
            exportContent.AppendLine($"Health document report for Chef: {loggedInChefID}");
            exportContent.AppendLine($"HealthDocID: {healthDoc.HealthDocID}");
            exportContent.AppendLine($"Start date: {start.ToString("yyyy-MM-dd")}");
            exportContent.AppendLine($"End date: {end.ToString("yyyy-MM-dd")}");
            exportContent.AppendLine($"Exported on: {currentDate.ToString("yyyy-MM-dd")}");
            exportContent.AppendLine("Report items:");

            // Fetch items from HealthDocReport
            var healthDocReportItems = db.Table<HealthDocReport>()
                                         .Where(hd => hd.HealthDocID == healthDoc.HealthDocID && hd.ChefID == loggedInChefID)
                                         .ToList();

            foreach (var item in healthDocReportItems)
            {
                exportContent.AppendLine($"Item: {item.ItemName}, Quantity: {item.Quantity}, Expiration date: {item.ExpirationDate}");
            }

            // Step 5: Export the file
            string fileName = $"{loggedInChefID}_exported_report_{healthDoc.HealthDocID}.txt";
            string filePath = string.Empty;

#if WINDOWS
        string directoryPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
        filePath = Path.Combine(directoryPath, fileName);
        File.WriteAllText(filePath, exportContent.ToString());
        await DisplayAlert("Success", $"Health document exported successfully to:\n{filePath}", "OK");

#elif ANDROID
        string result = await SaveFileToDownloadsAndroid(fileName, exportContent.ToString());
        await DisplayAlert("Export Status", result, "OK");
#endif

            // Step 6: Delete the HealthDocSetup entry
            db.Execute("DELETE FROM HealthDocSetup WHERE chefID = ?", loggedInChefID);

            // Step 7: Insert a notification for the exported health document
            string notificationMessage = $"Health document with start date: {start.ToString("yyyy-MM-dd")} and end date: {end.ToString("yyyy-MM-dd")} exported.";
            db.Execute("INSERT INTO Notifications (dateOfNotification, notificationMessage, chefID) VALUES (?, ?, ?)",
                       DateTime.Now.ToString("yyyy-MM-dd"), notificationMessage, loggedInChefID);
        }
    }

#if ANDROID
private async Task<string> SaveFileToDownloadsAndroid(string fileName, string content)
{
    try
    {
        var context = Android.App.Application.Context;
        var contentResolver = context.ContentResolver;
        var values = new ContentValues();

        values.Put(MediaStore.IMediaColumns.DisplayName, fileName);
        values.Put(MediaStore.IMediaColumns.MimeType, "text/plain");
        values.Put(MediaStore.Downloads.InterfaceConsts.RelativePath, "Download/");

        var externalUri = MediaStore.Downloads.ExternalContentUri;
        var fileUri = contentResolver.Insert(externalUri, values);

        if (fileUri == null)
            return "Failed to create file in Downloads.";

        using (var stream = contentResolver.OpenOutputStream(fileUri))
        {
            if (stream == null)
                return "Failed to open output stream.";

            byte[] buffer = Encoding.UTF8.GetBytes(content);
            await stream.WriteAsync(buffer, 0, buffer.Length);
        }

        return $"File saved successfully: {fileName} in Downloads";
    }
    catch (Exception ex)
    {
        return "Error: " + ex.Message;
    }
}
#endif


    // Navigate back to ChefLoginPage when "Log Out" is clicked
    private async void OnLogOutClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ChefLoginPage());
    }

}