using FridgeSystem2.Models;  // Assuming you have a Driver model
using SQLite;
using System;
using Microsoft.Maui.Controls;

namespace FridgeSystem2;

public partial class DriverCreateAccount : ContentPage
{
    public DriverCreateAccount()
    {
        InitializeComponent();
    }

    // Handle the Create Account button click
    private async void OnCreateAccountClicked(object sender, EventArgs e)
    {
        string fullName = driverFullNameEntry.Text;
        string password = driverPassEntry.Text;

        // Validate inputs
        if (string.IsNullOrEmpty(fullName) || string.IsNullOrEmpty(password))
        {
            await DisplayAlert("Input Error", "Please enter both Full Name and Password.", "OK");
            return;
        }

        using (var db = new SQLiteConnection(AppDatabase.DbPath))
        {
            // Fetch the last driver record to auto-generate driverID
            var lastDriver = db.Table<Driver>().OrderByDescending(d => d.DriverID).FirstOrDefault();
            int newDriverIDNumber = 1;

            if (lastDriver != null)
            {
                // Extract the number from the last driverID and increment it
                string lastDriverID = lastDriver.DriverID;
                if (lastDriverID.StartsWith("driver") && int.TryParse(lastDriverID.Substring(6), out int lastDriverNumber))
                {
                    newDriverIDNumber = lastDriverNumber + 1;
                }
            }

            // Generate the new driverID
            string newDriverID = "driver" + newDriverIDNumber;

            // Create new driver record
            var newDriver = new Driver
            {
                DriverID = newDriverID,
                DriverFullName = fullName,
                DriverPass = password
            };

            // Insert the new driver into the database
            db.Insert(newDriver);

            // Display success message with the generated driverID
            await DisplayAlert("Success", $"Account created with driverID equal to {newDriverID}", "OK");

            // Navigate back to the DriverLoginPage after successful account creation
            await Navigation.PushAsync(new DriverLoginPage());
        }
    }


    // Handle the Back button click
    private async void OnBackClicked(object sender, EventArgs e)
    {
        // Navigate back to the DriverLoginPage
        await Navigation.PushAsync(new DriverLoginPage());
    }
}
