using SQLite;
using FridgeSystem2.Models;

namespace FridgeSystem2;

public partial class AdminViewChefAccounts : ContentPage
{
    public AdminViewChefAccounts()
    {
        InitializeComponent();
        LoadChefAccounts();
    }

    private void LoadChefAccounts()
    {
        try
        {
            using (var connection = new SQLiteConnection(AppDatabase.DbPath))
            {
                connection.CreateTable<Chef>(); // Ensure the table exists

                var chefs = connection.Table<Chef>().ToList();

                // Format data with column labels
                var formattedChefs = chefs.Select(chef => new
                {
                    DisplayText = $"Chef ID: {chef.ChefID}\n" +
                                  $"Chef Password: {chef.ChefPass}\n" +
                                  $"Chef Rear Door OTP: {chef.ChefRearDoorOTP}\n" +
                                  $"Restaurant Address: {chef.RestaurantAddress}"
                }).ToList();

                ChefAccountsListView.ItemsSource = formattedChefs;
            }
        }
        catch (Exception ex)
        {
            DisplayAlert("Error", $"Failed to load chef accounts: {ex.Message}", "OK");
        }
    }

    private async void OnBackToAdminHomeClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync(); // Go back to AdminHomePage
    }
}
