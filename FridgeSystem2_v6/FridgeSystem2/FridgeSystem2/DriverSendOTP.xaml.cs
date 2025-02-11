using FridgeSystem2.Models;
using SQLite;
using System;
using System.Linq;
using Microsoft.Maui.Controls;

namespace FridgeSystem2;

public partial class DriverSendOTP : ContentPage
{
    private string loggedInDriverID;

    public DriverSendOTP(string driverID)
    {
        InitializeComponent();
        this.loggedInDriverID = driverID;
    }

    private async void OnSendOTPRequestClicked(object sender, EventArgs e)
    {
        string fridgeID = fridgeIDEntry.Text?.Trim();
        string activeBuyOrderIDText = activeBuyOrderIDEntry.Text?.Trim();

        // Validate inputs
        if (string.IsNullOrEmpty(fridgeID) || string.IsNullOrEmpty(activeBuyOrderIDText) || !int.TryParse(activeBuyOrderIDText, out int activeBuyOrderID))
        {
            await DisplayAlert("Input Error", "Please enter valid Fridge ID and Active Buy Order ID.", "OK");
            return;
        }

        using (var db = new SQLiteConnection(AppDatabase.DbPath))
        {
            // Check if an OTP request already exists for this driver and active buy order
            var existingOTPRequest = db.Table<OTPRequests>()
                .FirstOrDefault(req => req.ChefID == fridgeID && req.DriverID == loggedInDriverID && req.ActiveBuyOrderID == activeBuyOrderID);

            if (existingOTPRequest != null)
            {
                await DisplayAlert("Request Exists", "Cannot create OTP request as you already have one for this active buy order.", "OK");
                return;
            }

            // Check if the active buy order exists for this Fridge ID
            var activeBuyOrder = db.Table<ActiveBuyOrders>()
                .FirstOrDefault(order => order.ActiveBuyOrderID == activeBuyOrderID && order.ChefID == fridgeID);

            if (activeBuyOrder == null)
            {
                await DisplayAlert("Invalid Order", "Cannot create OTP request as the entered active buy order ID doesn't exist for this Fridge ID.", "OK");
                return;
            }

            // Get the driver's full name from the Driver table
            var driver = db.Table<Driver>().FirstOrDefault(d => d.DriverID == loggedInDriverID);
            if (driver == null)
            {
                await DisplayAlert("Error", "Driver information not found.", "OK");
                return;
            }

            // Insert the new OTP request
            var newOTPRequest = new OTPRequests
            {
                ChefID = fridgeID,
                DriverID = loggedInDriverID,
                DriverFullName = driver.DriverFullName,
                Accepted = 0, // Default not accepted
                ActiveBuyOrderID = activeBuyOrderID
            };

            db.Insert(newOTPRequest);

            await DisplayAlert("Success", "OTP Request Sent Successfully.", "OK");
        }
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new DriverHomePage(loggedInDriverID));
    }
}
