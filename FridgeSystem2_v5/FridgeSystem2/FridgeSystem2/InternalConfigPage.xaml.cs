using FridgeSystem2.Models;
using SQLite;
using System;
using System.IO;

namespace FridgeSystem2;

public partial class InternalConfigPage : ContentPage
{
	public InternalConfigPage()
	{
		InitializeComponent();
	}

    // Handle the Configure Rear Door button click
    private async void OnConfigureInternalDoorClicked(object sender, EventArgs e)
    {
        string chefID = ChefIDEntry.Text;
        string chefPass = ChefPassEntry.Text;

        // Validate input fields
        if (string.IsNullOrEmpty(chefID) || string.IsNullOrEmpty(chefPass))
        {
            await DisplayAlert("Error", "Please enter both Chef ID and Password.", "OK");
            return;
        }

        try
        {
            // Open the database connection
            using (var db = new SQLiteConnection(AppDatabase.DbPath))
            {
                // Check if a matching Chef exists
                var chef = db.Table<Chef>().FirstOrDefault(c => c.ChefID == chefID && c.ChefPass == chefPass);

                if (chef != null)
                {
                    // Overwrite rear_config.txt with the ChefID
                    File.WriteAllText(AppDatabase.InternalConfigPath, chefID);

                    await DisplayAlert("Success", "Internal door configured successfully!", "OK");

                    // Navigate back to MainPage
                    await Navigation.PopToRootAsync();
                }
                else
                {
                    await DisplayAlert("Error", "Invalid Chef ID or Password.", "OK");
                }
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to configure rear door: {ex.Message}", "OK");
        }
    }

    // Handle the Close App button click
    private async void OnCloseAppClicked(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync(); // Navigate back to MainPage
    }

}