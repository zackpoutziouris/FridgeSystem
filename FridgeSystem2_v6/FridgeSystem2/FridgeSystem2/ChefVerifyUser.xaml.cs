using FridgeSystem2.Models;
using SQLite;
using System;
using Microsoft.Maui.Controls;

namespace FridgeSystem2;

public partial class ChefVerifyUser : ContentPage
{
    private string loggedInChefID;

    public ChefVerifyUser(string chefID)
    {
        InitializeComponent();
        this.loggedInChefID = chefID;
    }

    // Back button clicked
    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ChefHomePage(loggedInChefID));
    }

    // Verify account button clicked
    private async void OnVerifyAccountClicked(object sender, EventArgs e)
    {
        string enteredChefID = chefIDEntry.Text?.Trim();
        string enteredPassword = chefPassEntry.Text?.Trim();

        if (string.IsNullOrEmpty(enteredChefID) || string.IsNullOrEmpty(enteredPassword))
        {
            await DisplayAlert("Error", "Please enter both Chef ID and Password.", "OK");
            return;
        }

        // Check if the entered Driver ID matches the logged in Driver ID
        if (enteredChefID != loggedInChefID)
        {
            await DisplayAlert("Error", "Chef ID entered is not your own Chef ID, please try again.", "OK");
            return;
        }

        using (var db = new SQLiteConnection(AppDatabase.DbPath))
        {
            // SQL command to check if the chefID and password match in the database
            string sqlQuery = "SELECT COUNT(*) FROM Chef WHERE ChefID = ? AND ChefPass = ?";
            var result = db.ExecuteScalar<int>(sqlQuery, enteredChefID, enteredPassword);

            if (result > 0)
            {
                // Verification successful
                await DisplayAlert("Verification Successful", "Chef account verified.", "OK");

                // Navigate to ChefChangePassword page
                await Navigation.PushAsync(new ChefChangePassword(loggedInChefID));
            }
            else
            {
                // Verification failed
                await DisplayAlert("Verification Failed", "Failed to verify the Chef ID and password.", "OK");
            }
        }
    }

}
