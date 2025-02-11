using FridgeSystem2.Models;
using SQLite;
using System;
using System.Text.RegularExpressions;

namespace FridgeSystem2;

public partial class ChefChangeRestaurantAddress : ContentPage
{
    private string loggedInChefID;

    public ChefChangeRestaurantAddress(string chefID)
    {
        InitializeComponent();
        this.loggedInChefID = chefID;
        LoadCurrentAddress();
    }

    // Load and Display Current Address
    private void LoadCurrentAddress()
    {
        using (var db = new SQLiteConnection(AppDatabase.DbPath))
        {
            var chef = db.Table<Chef>().FirstOrDefault(c => c.ChefID == loggedInChefID);
            if (chef != null)
            {
                currentAddressLabel.Text = chef.RestaurantAddress ?? "No address set.";
            }
            else
            {
                currentAddressLabel.Text = "Error: Chef not found.";
            }
        }
    }

    // Change Address Button Clicked
    private async void OnChangeAddressClicked(object sender, EventArgs e)
    {
        string newAddress = restaurantAddressEntry.Text?.Trim();

        // Validate postcode format
        if (string.IsNullOrEmpty(newAddress) || !IsValidUKPostcode(newAddress))
        {
            await DisplayAlert("Invalid Address", "Please enter a valid UK postcode format.", "OK");
            return;
        }

        using (var db = new SQLiteConnection(AppDatabase.DbPath))
        {
            var chef = db.Table<Chef>().FirstOrDefault(c => c.ChefID == loggedInChefID);
            if (chef == null)
            {
                await DisplayAlert("Error", "Chef not found.", "OK");
                return;
            }

            chef.RestaurantAddress = newAddress;
            db.Update(chef);

            await DisplayAlert("Success", "Restaurant address updated successfully.", "OK");

            // Refresh the displayed address
            currentAddressLabel.Text = newAddress;
        }
    }

    // Navigate back to ChefHomePage
    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ChefHomePage(loggedInChefID));
    }

    // UK Postcode Validation
    private bool IsValidUKPostcode(string postcode)
    {
        string pattern = @"^([A-Z]{1,2}\d[A-Z\d]? \d[A-Z]{2})$";
        return Regex.IsMatch(postcode, pattern, RegexOptions.IgnoreCase);
    }
}
