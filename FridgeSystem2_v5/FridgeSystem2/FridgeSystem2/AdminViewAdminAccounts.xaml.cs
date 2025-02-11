using SQLite;
using FridgeSystem2.Models;

namespace FridgeSystem2;

public partial class AdminViewAdminAccounts : ContentPage
{
    public AdminViewAdminAccounts()
    {
        InitializeComponent();
        LoadAdminAccounts();
    }

    private void LoadAdminAccounts()
    {
        try
        {
            using (var connection = new SQLiteConnection(AppDatabase.DbPath))
            {
                connection.CreateTable<Admin>(); // Ensure the table exists

                var admins = connection.Table<Admin>().ToList();

                // Format data with column labels
                var formattedAdmins = admins.Select(admin => new
                {
                    DisplayText = $"Admin ID: {admin.AdminID}\n" +
                                  $"Admin Password: {admin.AdminPass}"
                }).ToList();

                AdminAccountsListView.ItemsSource = formattedAdmins;
            }
        }
        catch (Exception ex)
        {
            DisplayAlert("Error", $"Failed to load admin accounts: {ex.Message}", "OK");
        }
    }

    private async void OnBackToAdminHomeClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync(); // Go back to AdminHomePage
    }
}
