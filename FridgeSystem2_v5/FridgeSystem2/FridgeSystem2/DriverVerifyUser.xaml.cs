using FridgeSystem2.Models;
using SQLite;
using System;
using Microsoft.Maui.Controls;

namespace FridgeSystem2;

public partial class DriverVerifyUser : ContentPage
{
    private string loggedInDriverID;

    public DriverVerifyUser(string driverID)
	{
		InitializeComponent();
        this.loggedInDriverID = driverID;
    }

    // Back button clicked
    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new DriverHomePage(loggedInDriverID));
    }

    // Verify account button clicked
    private async void OnVerifyAccountClicked(object sender, EventArgs e)
    {
        string enteredDriverID = driverIDEntry.Text?.Trim();
        string enteredPassword = driverPassEntry.Text?.Trim();

        if (string.IsNullOrEmpty(enteredDriverID) || string.IsNullOrEmpty(enteredPassword))
        {
            await DisplayAlert("Error", "Please enter both Driver ID and Password.", "OK");
            return;
        }

        // Check if the entered Driver ID matches the logged in Driver ID
        if (enteredDriverID != loggedInDriverID)
        {
            await DisplayAlert("Error", "Driver ID entered is not your own Driver ID, please try again.", "OK");
            return;
        }

        using (var db = new SQLiteConnection(AppDatabase.DbPath))
        {
            // SQL command to check if the driverID and password match in the database
            string sqlQuery = "SELECT COUNT(*) FROM Driver WHERE DriverID = ? AND DriverPass = ?";
            var result = db.ExecuteScalar<int>(sqlQuery, enteredDriverID, enteredPassword);

            if (result > 0)
            {
                // Verification successful
                await DisplayAlert("Verification Successful", "Driver account verified.", "OK");

                // Navigate to DriverChangePassword page
                await Navigation.PushAsync(new DriverChangePassword(enteredDriverID));
            }
            else
            {
                // Verification failed
                await DisplayAlert("Verification Failed", "Failed to verify the Driver ID and password.", "OK");
            }
        }
    }


}