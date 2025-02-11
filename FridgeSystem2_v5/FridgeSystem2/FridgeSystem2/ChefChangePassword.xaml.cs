using FridgeSystem2.Models;
using SQLite;
using System;
using Microsoft.Maui.Controls;

namespace FridgeSystem2;

public partial class ChefChangePassword : ContentPage
{
    private string loggedInChefID;

    public ChefChangePassword(string chefID)
    {
        InitializeComponent();
        this.loggedInChefID = chefID;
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
            var chef = db.Table<Chef>().FirstOrDefault(c => c.ChefID == loggedInChefID);

            if (chef != null)
            {
                // Update password in the database
                chef.ChefPass = newPassword;
                db.Update(chef);

                await DisplayAlert("Success", "Password changed successfully.", "OK");

                // Navigate back to ChefHomePage
                await Navigation.PushAsync(new ChefHomePage(loggedInChefID));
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
        // Navigate back to ChefHomePage without making any changes
        await Navigation.PushAsync(new ChefHomePage(loggedInChefID));
    }
}
