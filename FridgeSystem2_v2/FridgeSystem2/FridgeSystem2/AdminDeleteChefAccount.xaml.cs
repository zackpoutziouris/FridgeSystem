using SQLite;
using FridgeSystem2.Models;

namespace FridgeSystem2;

public partial class AdminDeleteChefAccount : ContentPage
{
    public AdminDeleteChefAccount()
    {
        InitializeComponent();
    }

    private async void OnDeleteChefAccountClicked(object sender, EventArgs e)
    {
        string chefID = ChefIDEntry.Text?.Trim();

        if (string.IsNullOrEmpty(chefID))
        {
            await DisplayAlert("Error", "Please enter a Chef ID.", "OK");
            return;
        }

        try
        {
            using (var connection = new SQLiteConnection(AppDatabase.DbPath))
            {
                var chef = connection.Table<Chef>().FirstOrDefault(c => c.ChefID == chefID);
                if (chef == null)
                {
                    await DisplayAlert("Error", "Chef ID not found.", "OK");
                    return;
                }

                connection.Delete(chef);
                await DisplayAlert("Success", "Chef account deleted successfully.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to delete chef account: {ex.Message}", "OK");
        }
    }

    private async void OnReturnToAdminHomeClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync(); // Go back to AdminHomePage
    }
}
