namespace FridgeSystem2;
using FridgeSystem2.Models;
using SQLite;
using System.Text.RegularExpressions;

public partial class AdminCreateChefAccount : ContentPage
{
    public AdminCreateChefAccount()
    {
        InitializeComponent();
    }

    static bool IsValidPostcode(string address)
    {
        if (string.IsNullOrEmpty(address))
        {
            return false;
        }

        // Regex pattern for UK postcode formats
        string postcodePattern = @"^(?:[A-Z]{1,2}[0-9][A-Z0-9]?|[A-Z][0-9][A-Z]|[A-Z]{2}[0-9]{1,2}) [0-9][A-Z]{2}$";

        return Regex.IsMatch(address, postcodePattern);
    }

    // Stub function for creating a chef account
    private async void OnCreateAccountClicked(object sender, EventArgs e)
    {
        // Get values entered by the user
        var chefID = ChefIDEntry.Text;
        var chefPass = ChefPassEntry.Text;
        var restaurantAddress = RestaurantAddressEntry.Text;

        // Check if any field is empty
        if (string.IsNullOrEmpty(chefID) || string.IsNullOrEmpty(chefPass) || string.IsNullOrEmpty(restaurantAddress))
        {
            await DisplayAlert("Error", "Please fill in all fields.", "OK");
            return;
        }

        // Validate the restaurant address
        if (!IsValidPostcode(restaurantAddress))
        {
            await DisplayAlert("Error", "Please enter a valid restaurant address.", "OK");
            return;
        }

        // Get the dbPath from AppDatabase singleton
        string dbPath = AppDatabase.DbPath;

        try
        {
            using (var db = new SQLiteConnection(dbPath))
            {
                // Check if the chefID already exists in the Chef table
                var existingChef = db.Table<Chef>().FirstOrDefault(c => c.ChefID == chefID);

                if (existingChef != null)
                {
                    // If chefID already exists, display an error message
                    await DisplayAlert("Error", "There is already a chef in the Chef table with that ID.", "OK");
                }
                else
                {
                    // Generate a random number for chefRearDoorOTP
                    Random random = new Random();
                    int chefRearDoorOTP = random.Next(10000000, 100000000);

                    // Create a new Chef entry
                    var newChef = new Chef
                    {
                        ChefID = chefID,
                        ChefPass = chefPass,
                        RestaurantAddress = restaurantAddress,
                        ChefRearDoorOTP = chefRearDoorOTP
                    };

                    // Insert the new Chef entry into the database
                    db.Insert(newChef);

                    // Display a success message
                    await DisplayAlert("Success", "Chef account created successfully.", "OK");
                }
            }
        }
        catch (Exception ex)
        {
            // Handle any errors that may occur during the database operation
            await DisplayAlert("Error", $"An error occurred: {ex.Message}", "OK");
        }
    }

    // Navigate back to AdminHomePage
    private async void OnReturnToAdminHomePageClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync(); // This will take the user back to the AdminHomePage
    }
}
