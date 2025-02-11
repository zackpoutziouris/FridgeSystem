using FridgeSystem2.Models;
using SQLite;
using System;
using Microsoft.Maui.Controls;

namespace FridgeSystem2;

public partial class DriverChangePassword : ContentPage
{
    private string loggedInDriverID;

    public DriverChangePassword(string driverID)
	{
		InitializeComponent();
        this.loggedInDriverID = driverID;
    }

    // Change Password button clicked
    private async void OnChangePasswordClicked(object sender, EventArgs e)
    {
        string newPassword = newPasswordEntry.Text?.Trim();

        if (string.IsNullOrEmpty(newPassword))
        {
            await DisplayAlert("Error", "Please enter a new password.", "OK");
            return;
        }

        using (var db = new SQLiteConnection(AppDatabase.DbPath))
        {
            var driver = db.Table<Driver>().FirstOrDefault(d => d.DriverID == loggedInDriverID);

            if (driver != null)
            {
                // Update password in the database
                driver.DriverPass = newPassword;
                db.Update(driver);

                await DisplayAlert("Success", "Password changed successfully.", "OK");

                // Navigate back to DriverHomePage
                await Navigation.PushAsync(new DriverHomePage(loggedInDriverID));
            }
            else
            {
                await DisplayAlert("Error", "Chef not found.", "OK");
            }
        }
    }

    // Cancel button clicked
    private async void OnCancelClicked(object sender, EventArgs e)
    {
        // Navigate back to DriverHomePage without making any changes
        await Navigation.PushAsync(new DriverHomePage(loggedInDriverID));
    }

}