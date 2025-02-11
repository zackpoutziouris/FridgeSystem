using FridgeSystem2.Models;  // Assuming you have a Driver model
using SQLite;
using System;
using Microsoft.Maui.Controls;

namespace FridgeSystem2;

public partial class DriverLoginPage : ContentPage
{
    public DriverLoginPage()
    {
        InitializeComponent();
    }

    // Handle the Log In button click
    private async void OnLoginClicked(object sender, EventArgs e)
    {
        string driverID = driverIDEntry.Text;
        string driverPass = driverPassEntry.Text;

        if (string.IsNullOrEmpty(driverID) || string.IsNullOrEmpty(driverPass))
        {
            await DisplayAlert("Input Error", "Please enter both Driver ID and Password.", "OK");
            return;
        }

        using (var db = new SQLiteConnection(AppDatabase.DbPath))
        {
            // Fetch the driver record from the database
            var driver = db.Table<Driver>()
                           .FirstOrDefault(d => d.DriverID == driverID && d.DriverPass == driverPass);

            if (driver == null)
            {
                await DisplayAlert("Login Failed", "Invalid Driver ID or Password.", "OK");
            }
            else
            {
                // Navigate to DriverHomePage with the driverID
                await Navigation.PushAsync(new DriverHomePage(driverID));
            }
        }
    }

    // Handle the Create Account button click
    private async void OnCreateAccountClicked(object sender, EventArgs e)
    {
        // Navigate to DriverCreateAccount page
        await Navigation.PushAsync(new DriverCreateAccount());
    }

    // Handle the Close App button click
    private async void OnCloseAppClicked(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync(); // Navigates back to MainPage
    }

}
