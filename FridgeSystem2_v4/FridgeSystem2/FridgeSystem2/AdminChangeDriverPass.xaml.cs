using SQLite;
using FridgeSystem2.Models;

namespace FridgeSystem2;

public partial class AdminChangeDriverPass : ContentPage
{
    public AdminChangeDriverPass()
    {
        InitializeComponent();
    }

    private async void OnUpdatePasswordClicked(object sender, EventArgs e)
    {
        string driverID = DriverIDEntry.Text;
        string newPassword = NewPasswordEntry.Text;

        if (string.IsNullOrEmpty(driverID) || string.IsNullOrEmpty(newPassword))
        {
            await DisplayAlert("Error", "Please enter both the Driver ID and the new password.", "OK");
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

                // Update the driver's password
                driver.DriverPass = newPassword;
                connection.Update(driver);

                await DisplayAlert("Success", "Driver password updated successfully.", "OK");
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"Failed to update driver password: {ex.Message}", "OK");
        }
    }

    private async void OnBackToAdminHomeClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync(); // Go back to AdminHomePage
    }
}
