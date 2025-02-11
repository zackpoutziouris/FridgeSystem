using SQLite;
using FridgeSystem2.Models;

namespace FridgeSystem2;

public partial class AdminCreateAdminAccount : ContentPage
{
    public AdminCreateAdminAccount()
    {
        InitializeComponent();
    }

    private async void OnCreateAdminAccountClicked(object sender, EventArgs e)
    {
        if (!int.TryParse(AdminIDEntry.Text, out int adminID))
        {
            await DisplayAlert("Error", "Admin ID must be a valid number.", "OK");
            return;
        }

        string adminPass = AdminPassEntry.Text;

        // Check if Admin ID and Password are valid
        if (string.IsNullOrEmpty(adminPass))
        {
            await DisplayAlert("Error", "Admin Password cannot be empty.", "OK");
            return;
        }

        try
        {
            using (var connection = new SQLiteConnection(AppDatabase.DbPath))
            {
                connection.CreateTable<Admin>(); // Ensure the table exists

                // Check if an admin with the given AdminID already exists
                var existingAdmin = connection.Find<Admin>(adminID);
                if (existingAdmin != null)
                {
                    await DisplayAlert("Error", "An admin with this ID already exists.", "OK");
                    return;
                }

                // Create new Admin object
                var newAdmin = new Admin
                {
                    AdminID = adminID, // AdminID is manually assigned instead of auto-increment
                    AdminPass = adminPass
                };

                // Insert new admin record
                connection.Insert(newAdmin);

                await DisplayAlert("Success", "Admin account created successfully.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to create admin account: {ex.Message}", "OK");
        }
    }

    private async void OnBackToAdminHomeClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync(); // Go back to AdminHomePage
    }
}
