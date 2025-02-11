using SQLite;
using FridgeSystem2.Models;

namespace FridgeSystem2;

public partial class AdminViewDriverAccounts : ContentPage
{
    public AdminViewDriverAccounts()
    {
        InitializeComponent();
        LoadDriverAccounts();
    }

    private void LoadDriverAccounts()
    {
        try
        {
            using (var connection = new SQLiteConnection(AppDatabase.DbPath))
            {
                connection.CreateTable<Driver>(); // Ensure the table exists

                var drivers = connection.Table<Driver>().ToList();

                // Format data with column labels
                var formattedDrivers = drivers.Select(driver => new
                {
                    DisplayText = $"Driver ID: {driver.DriverID}\n" +
                                  $"Driver Full Name: {driver.DriverFullName}\n" +
                                  $"Driver Password: {driver.DriverPass}"
                }).ToList();

                DriverAccountsListView.ItemsSource = formattedDrivers;
            }
        }
        catch (Exception ex)
        {
            DisplayAlert("Error", $"Failed to load driver accounts: {ex.Message}", "OK");
        }
    }

    private async void OnBackToAdminHomeClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync(); // Go back to AdminHomePage
    }
}
