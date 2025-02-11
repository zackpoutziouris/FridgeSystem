using FridgeSystem2.Models;
using Microsoft.Maui.Controls;
using SQLite;

namespace FridgeSystem2
{
    public partial class AdminLoginPage : ContentPage
    {
        public AdminLoginPage()
        {
            InitializeComponent();
        }

        // Handle login logic
        private async void OnLoginClicked(object sender, EventArgs e)
        {
            // Get values entered by the user
            var adminIDText = AdminIdEntry.Text;
            var adminPass = PasswordEntry.Text;

            // Validate if both fields are entered
            if (string.IsNullOrEmpty(adminIDText) || string.IsNullOrEmpty(adminPass))
            {
                await DisplayAlert("Error", "Please enter both Admin ID and Password.", "OK");
                return;
            }

            // Convert the admin ID from string to int
            if (!int.TryParse(adminIDText, out int adminID))
            {
                await DisplayAlert("Error", "Invalid Admin ID format.", "OK");
                return;
            }

            // Get the dbPath from AppDatabase singleton
            string dbPath = AppDatabase.DbPath;

            try
            {
                // Open the database connection
                using (var db = new SQLiteConnection(dbPath))
                {
                    // Query the Admin table to find the matching credentials
                    var admin = db.Table<Admin>().FirstOrDefault(a => a.AdminID == adminID && a.AdminPass == adminPass);

                    if (admin != null)
                    {
                        // Pass the logged-in admin ID to AdminHomePage
                        await Navigation.PushAsync(new AdminHomePage(adminID));
                    }
                    else
                    {
                        await DisplayAlert("Error", "Invalid admin credentials", "OK");
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"An error occurred while checking credentials: {ex.Message}", "OK");
            }
        }



        // Return to the MainPage when Close App button is clicked
        private async void OnCloseAppClicked(object sender, EventArgs e)
        {
            await Navigation.PopToRootAsync(); // Navigates back to MainPage
        }
    }
}
