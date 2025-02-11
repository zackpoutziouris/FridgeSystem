using SQLite;
using FridgeSystem2.Models;

namespace FridgeSystem2;

public partial class AdminDeleteDriverAccount : ContentPage
{
    public AdminDeleteDriverAccount()
    {
        InitializeComponent();
    }

    private async void OnDeleteAccountClicked(object sender, EventArgs e)
    {
        string driverID = DriverIDEntry.Text;

        if (string.IsNullOrEmpty(driverID))
        {
            await DisplayAlert("Error", "Please enter a Driver ID.", "OK");
            return;
        }

        try
        {
            using (var connection = new SQLiteConnection(AppDatabase.DbPath))
            {
                connection.CreateTable<Driver>(); // Ensure the table exists

                // Find the driver by DriverID
                var driver = connection.Table<Driver>().FirstOrDefault(d => d.DriverID == driverID);

                if (driver == null)
                {
                    await DisplayAlert("Error", "Driver ID not found.", "OK");
                    return;
                }

                // Delete the driver
                connection.Delete(driver);

                await DisplayAlert("Success", "Driver account deleted successfully.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to delete driver account: {ex.Message}", "OK");
        }
    }

    private async void OnBackToAdminHomeClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync(); // Go back to AdminHomePage
    }
}
