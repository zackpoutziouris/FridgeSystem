using FridgeSystem2.Models;
using Microsoft.Maui.Controls;
using SQLite;

namespace FridgeSystem2;

public partial class ChefLoginPage : ContentPage
{
	public ChefLoginPage()
	{
		InitializeComponent();
	}

    // Handle login logic
    private async void OnLoginClicked(object sender, EventArgs e)
    {
        // Get values entered by the user
        var chefIDText = ChefIdEntry.Text;
        var chefPass = PasswordEntry.Text;

        // Validate if both fields are entered
        if (string.IsNullOrEmpty(chefIDText) || string.IsNullOrEmpty(chefPass))
        {
            await DisplayAlert("Error", "Please enter both Chef ID and Password.", "OK");
            return;
        }

        // Get the dbPath from AppDatabase singleton
        string dbPath = AppDatabase.DbPath;

        try
        {
            // Open the database connection
            using (var db = new SQLiteConnection(dbPath))
            {
                // Query the Admin table to find the matching credentials
                var chef = db.Table<Chef>().FirstOrDefault(c => c.ChefID == chefIDText && c.ChefPass == chefPass);

                if (chef != null)
                {
                    // Pass the logged-in chef ID to ChefHomePage
                    await Navigation.PushAsync(new ChefHomePage(chefIDText));
                }
                else
                {
                    await DisplayAlert("Error", "Invalid chef credentials", "OK");
                }
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"An error occurred while checking credentials: {ex.Message}", "OK");
        }
    }



    // Return to the MainPage when Close App button is clicked
    private async void OnCloseAppClicked(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync(); // Navigates back to MainPage
    }

}