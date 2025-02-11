using SQLite;
using FridgeSystem2.Models;

namespace FridgeSystem2;

public partial class AdminDeleteAdminAccount : ContentPage
{
    private int loggedInAdminID;  // Store the logged-in admin ID

    public AdminDeleteAdminAccount(int loggedInAdminID)
    {
        InitializeComponent();
        this.loggedInAdminID = loggedInAdminID;
    }

    private async void OnDeleteAdminAccountClicked(object sender, EventArgs e)
    {
        if (!int.TryParse(AdminIDEntry.Text, out int adminID))
        {
            await DisplayAlert("Error", "Please enter a valid Admin ID.", "OK");
            return;
        }

        if (adminID == loggedInAdminID)  // Prevent deleting yourself
        {
            await DisplayAlert("Error", "You cannot delete the currently logged-in admin account.", "OK");
            return;
        }

        try
        {
            using (var connection = new SQLiteConnection(AppDatabase.DbPath))
            {
                connection.CreateTable<Admin>();

                var adminToDelete = connection.Find<Admin>(adminID);
                if (adminToDelete == null)
                {
                    await DisplayAlert("Error", "Admin ID does not exist.", "OK");
                    return;
                }

                connection.Delete(adminToDelete);
                await DisplayAlert("Success", "Admin account deleted successfully.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to delete admin account: {ex.Message}", "OK");
        }
    }


    private async void OnBackToAdminHomeClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync();
    }
}
