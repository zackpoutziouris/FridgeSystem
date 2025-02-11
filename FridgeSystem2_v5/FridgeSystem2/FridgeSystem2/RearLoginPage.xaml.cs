using SQLite;
using FridgeSystem2.Models;

namespace FridgeSystem2;

public partial class RearLoginPage : ContentPage
{
    private string storedChefID; // Store the configured Chef ID

    public RearLoginPage(string chefID)
    {
        InitializeComponent();
        this.storedChefID = chefID; // Store the chef ID from the config file
    }

    // Login button logic
    private async void OnLoginClicked(object sender, EventArgs e)
    {
        string enteredChefID = ChefIDEntry.Text?.Trim();
        string enteredPassword = PasswordEntry.Text?.Trim();

        if (string.IsNullOrEmpty(enteredChefID) || string.IsNullOrEmpty(enteredPassword))
        {
            await DisplayAlert("Error", "Please enter both Chef ID and Password.", "OK");
            return;
        }

        try
        {
            // Ensure that the entered Chef ID matches the one stored in rear_config.txt
            if (enteredChefID != storedChefID)
            {
                await DisplayAlert("Error", "Entered Chef ID does not match the currently configured Chef.", "OK");
                return;
            }

            // Verify credentials in the database
            using (var db = new SQLiteConnection(AppDatabase.DbPath))
            {
                var chef = db.Table<Chef>().FirstOrDefault(c => c.ChefID == enteredChefID);

                if (chef != null && chef.ChefPass == enteredPassword)
                {
                    await DisplayAlert("Success", "Login successful. Redirecting to configuration page.", "OK");
                    await Navigation.PushAsync(new RearReConfigPage());
                }
                else
                {
                    await DisplayAlert("Error", "Incorrect password. Please try again.", "OK");
                }
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"An error occurred: {ex.Message}", "OK");
        }
    }

    // Back button logic
    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync(); // Go back to RearHomePage
    }
}
