using FridgeSystem2.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.IO;
using Microsoft.Maui.Storage;
using System.Text;
using System.Threading.Tasks;

#if ANDROID
using Android.Content;
using Android.Provider;
#endif

namespace FridgeSystem2;

public partial class ChefExportActiveBuyOrder : ContentPage
{
    private string loggedInChefID;

    public ChefExportActiveBuyOrder(string chefID)
    {
        InitializeComponent();
        this.loggedInChefID = chefID;
    }

    // Navigate back to ChefHomePage
    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ChefHomePage(loggedInChefID));
    }

    // Export Active Buy Order
    private async void OnExportBuyOrderClicked(object sender, EventArgs e)
    {
        if (!int.TryParse(activeBuyOrderIDEntry.Text, out int activeBuyOrderID))
        {
            await DisplayAlert("Invalid Input", "Please enter a valid Active Buy Order ID.", "OK");
            return;
        }

        using (var db = new SQLiteConnection(AppDatabase.DbPath))
        {
            // Fetch the active buy order details
            var activeBuyOrder = db.Table<ActiveBuyOrders>()
                                   .FirstOrDefault(o => o.ActiveBuyOrderID == activeBuyOrderID && o.ChefID == loggedInChefID);

            if (activeBuyOrder == null)
            {
                await DisplayAlert("Not Found", "No matching Active Buy Order found for this Chef ID.", "OK");
                return;
            }

            // Fetch all items related to this ActiveBuyOrderID
            var orderItems = db.Table<ActiveOrderItems>()
                               .Where(i => i.ActiveBuyOrderID == activeBuyOrderID)
                               .ToList();

            // Build the export content
            string exportContent = $"Active Buy Order ID: {activeBuyOrderID}\n" +
                                   $"Supplier: {activeBuyOrder.SupplierName}\n" +
                                   $"Restaurant Address: {activeBuyOrder.RestaurantAddress}\n" +
                                   $"Restaurant Fridge ID: {loggedInChefID}\n" +
                                   $"Order Date: {activeBuyOrder.OrderDate}\n\n" +
                                   "Items in this order:\n";

            foreach (var item in orderItems)
            {
                exportContent += $"{item.ItemName}: {item.ItemQuantity}\n";
            }

            // Determine the file path and save it based on platform
            string fileName = $"BuyOrder_{activeBuyOrderID}.txt";

#if WINDOWS
            string directoryPath = Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.UserProfile), "Downloads");
            string filePath = Path.Combine(directoryPath, fileName);
            File.WriteAllText(filePath, exportContent);
            await DisplayAlert("Success", $"Buy Order exported successfully to:\n{filePath}", "OK");

#elif ANDROID
            string result = await SaveFileToDownloadsAndroid(fileName, exportContent);
            await DisplayAlert("Export Status", result, "OK");
#endif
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
}
