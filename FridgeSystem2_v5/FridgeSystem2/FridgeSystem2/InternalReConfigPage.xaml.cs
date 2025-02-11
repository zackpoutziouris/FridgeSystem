using SQLite;

using SQLite;
using FridgeSystem2.Models;
using System.IO;

namespace FridgeSystem2;

public partial class InternalReConfigPage : ContentPage
{
	public InternalReConfigPage()
	{
		InitializeComponent();
	}

    private async void OnConfigureClicked(object sender, EventArgs e)
    {
        string newChefID = NewChefIDEntry.Text?.Trim();
        string newChefPass = NewChefPassEntry.Text?.Trim();

        if (string.IsNullOrEmpty(newChefID) || string.IsNullOrEmpty(newChefPass))
        {
            await DisplayAlert("Error", "Please enter both Chef ID and Password.", "OK");
            return;
        }

        try
        {
            using (var db = new SQLiteConnection(AppDatabase.DbPath))
            {
                var chef = db.Table<Chef>().FirstOrDefault(c => c.ChefID == newChefID && c.ChefPass == newChefPass);

                if (chef != null)
                {
                    // Overwrite internal_config.txt with the new Chef ID
                    await File.WriteAllTextAsync(AppDatabase.InternalConfigPath, newChefID);

                    await DisplayAlert("Success", "Internal door configuration updated.", "OK");

                    // Navigate to MainPage
                    await Navigation.PushAsync(new MainPage());
                }
                else
                {
                    await DisplayAlert("Error", "Invalid Chef ID or Password.", "OK");
                }
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"An error occurred: {ex.Message}", "OK");
        }
    }

    private async void OnCancelClicked(object sender, EventArgs e)
    {
        // Navigate to RearHomePage
        await Navigation.PushAsync(new InternalHomePage(File.ReadAllText(AppDatabase.InternalConfigPath).Trim()));
    }

}