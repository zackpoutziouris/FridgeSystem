using SQLite;
using FridgeSystem2.Models;

namespace FridgeSystem2;

public partial class AdminChangeChefPass : ContentPage
{
    public AdminChangeChefPass()
    {
        InitializeComponent();
    }

    private async void OnUpdatePasswordClicked(object sender, EventArgs e)
    {
        string chefID = ChefIDEntry.Text?.Trim();
        string newPassword = NewPasswordEntry.Text?.Trim();

        if (string.IsNullOrEmpty(chefID) || string.IsNullOrEmpty(newPassword))
        {
            await DisplayAlert("Error", "Both fields must be filled.", "OK");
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

                chef.ChefPass = newPassword;
                connection.Update(chef);

                await DisplayAlert("Success", "Password updated successfully.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to update password: {ex.Message}", "OK");
        }
    }

    private async void OnReturnToAdminHomeClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync(); // Go back to AdminHomePage
    }
}
