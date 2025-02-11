using FridgeSystem2.Models;
using SQLite;
using System.Collections.ObjectModel;
using System.Text.RegularExpressions;

namespace FridgeSystem2;

public partial class ChefManageFridgeItems : ContentPage
{
    private string loggedInChefID;
    private SQLiteConnection db;
    public ObservableCollection<FridgeItems> FridgeItems { get; set; } = new();

    public ChefManageFridgeItems(string chefID)
	{
		InitializeComponent();
        this.loggedInChefID = chefID;

        db = new SQLiteConnection(AppDatabase.DbPath);
        BindingContext = this; // Ensure UI binds to data
        LoadFridgeItems();
    }

    private void LoadFridgeItems()
    {
        var items = db.Query<FridgeItems>("SELECT * FROM FridgeItems WHERE ChefID = ?", loggedInChefID);

        FridgeItems.Clear(); // Clear old data before adding new items
        foreach (var item in items)
            FridgeItems.Add(item);

        OnPropertyChanged(nameof(FridgeItems)); // Notify UI of changes
    }

    private async void OnInsertItemClicked(object sender, EventArgs e)
    {
        string itemName = ItemNameEntry.Text;
        string expirationDateStr = ExpirationDateEntry.Text;
        string quantityStr = QuantityEntry.Text;

        if (string.IsNullOrEmpty(itemName) || string.IsNullOrEmpty(expirationDateStr) || string.IsNullOrEmpty(quantityStr))
        {
            await DisplayAlert("Error", "All fields must be filled out.", "OK");
            return;
        }

        if (!Regex.IsMatch(expirationDateStr, @"^\d{4}-\d{2}-\d{2}$") ||
            !DateTime.TryParseExact(expirationDateStr, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out DateTime expirationDate) ||
            expirationDate < DateTime.Now.Date)
        {
            await DisplayAlert("Error", "Expiration date must be YYYY-MM-DD and today or later.", "OK");
            return;
        }

        if (!int.TryParse(quantityStr, out int quantity) || quantity <= 0)
        {
            await DisplayAlert("Error", "Quantity must be a positive integer.", "OK");
            return;
        }

        var existingItem = db.FindWithQuery<FridgeItems>(
            "SELECT * FROM FridgeItems WHERE ItemName = ? AND ExpirationDate = ? AND ChefID = ?",
            itemName, expirationDateStr, loggedInChefID);

        if (existingItem != null)
        {
            db.Execute("UPDATE FridgeItems SET ItemQuantity = ItemQuantity + ? WHERE ItemName = ? AND ExpirationDate = ? AND ChefID = ?",
                quantity, itemName, expirationDateStr, loggedInChefID);
        }
        else
        {
            db.Execute("INSERT INTO FridgeItems (ItemName, ExpirationDate, ChefID, ItemQuantity, HasBeenAddedToHealthDocument, Threshold) VALUES (?, ?, ?, ?, 1, 1)",
                itemName, expirationDateStr, loggedInChefID, quantity);
        }

        LoadFridgeItems(); // Refresh list
        await DisplayAlert("Success", "Item added successfully!", "OK");
    }

    private async void OnRemoveItemClicked(object sender, EventArgs e)
    {
        string itemName = ItemNameEntry.Text;
        string expirationDateStr = ExpirationDateEntry.Text;
        string quantityStr = QuantityEntry.Text;

        if (string.IsNullOrEmpty(itemName) || string.IsNullOrEmpty(expirationDateStr) || string.IsNullOrEmpty(quantityStr))
        {
            await DisplayAlert("Error", "All fields must be filled out.", "OK");
            return;
        }

        if (!int.TryParse(quantityStr, out int quantity) || quantity <= 0)
        {
            await DisplayAlert("Error", "Quantity must be a positive integer.", "OK");
            return;
        }

        var existingItem = db.FindWithQuery<FridgeItems>(
            "SELECT * FROM FridgeItems WHERE ItemName = ? AND ExpirationDate = ? AND ChefID = ?",
            itemName, expirationDateStr, loggedInChefID);

        if (existingItem == null)
        {
            await DisplayAlert("Error", "Item not found in fridge.", "OK");
            return;
        }

        if (existingItem.ItemQuantity < quantity)
        {
            await DisplayAlert("Error", "Cannot remove more than existing quantity.", "OK");
            return;
        }

        int newQuantity = existingItem.ItemQuantity - quantity;

        if (newQuantity == 0)
        {
            db.Execute("INSERT INTO Notifications (DateOfNotification, NotificationMessage, ChefID) VALUES (?, ?, ?)",
                DateTime.Now.ToString("yyyy-MM-dd"), $"Item {itemName} removed completely from fridge on {DateTime.Now:yyyy-MM-dd}", loggedInChefID);

            db.Execute("DELETE FROM FridgeItems WHERE ItemName = ? AND ExpirationDate = ? AND ChefID = ?",
                itemName, expirationDateStr, loggedInChefID);
        }
        else
        {
            db.Execute("UPDATE FridgeItems SET ItemQuantity = ? WHERE ItemName = ? AND ExpirationDate = ? AND ChefID = ?",
                newQuantity, itemName, expirationDateStr, loggedInChefID);

            if (newQuantity < existingItem.Threshold)
            {
                db.Execute("INSERT INTO Notifications (DateOfNotification, NotificationMessage, ChefID) VALUES (?, ?, ?)",
                    DateTime.Now.ToString("yyyy-MM-dd"), $"Item quantity for {itemName} went below threshold set at {DateTime.Now:yyyy-MM-dd}", loggedInChefID);
            }
        }

        LoadFridgeItems(); // Refresh list
        await DisplayAlert("Success", "Item removed successfully!", "OK");
    }

    private async void OnUpdateThresholdClicked(object sender, EventArgs e)
    {
        string itemName = ThresholdItemNameEntry.Text;
        string expirationDateStr = ThresholdExpirationDateEntry.Text;
        string newThresholdStr = NewThresholdEntry.Text;

        if (string.IsNullOrEmpty(itemName) || string.IsNullOrEmpty(expirationDateStr) || string.IsNullOrEmpty(newThresholdStr))
        {
            await DisplayAlert("Error", "All fields must be filled out.", "OK");
            return;
        }

        if (!Regex.IsMatch(expirationDateStr, @"^\d{4}-\d{2}-\d{2}$") ||
            !DateTime.TryParseExact(expirationDateStr, "yyyy-MM-dd", null, System.Globalization.DateTimeStyles.None, out DateTime expirationDate) ||
            expirationDate < DateTime.Now.Date)
        {
            await DisplayAlert("Error", "Expiration date must be in the format YYYY-MM-DD and today or later.", "OK");
            return;
        }

        if (!int.TryParse(newThresholdStr, out int newThreshold) || newThreshold < 0)
        {
            await DisplayAlert("Error", "New threshold must be a positive integer.", "OK");
            return;
        }

        var existingItem = db.FindWithQuery<FridgeItems>(
            "SELECT * FROM FridgeItems WHERE ItemName = ? AND ExpirationDate = ? AND ChefID = ?",
            itemName, expirationDateStr, loggedInChefID);

        if (existingItem == null)
        {
            await DisplayAlert("Error", "Item not found in fridge.", "OK");
            return;
        }

        // Update the threshold
        db.Execute("UPDATE FridgeItems SET Threshold = ? WHERE ItemName = ? AND ExpirationDate = ? AND ChefID = ?",
            newThreshold, itemName, expirationDateStr, loggedInChefID);

        LoadFridgeItems(); // Refresh list of items
        await DisplayAlert("Success", "Threshold updated successfully!", "OK");
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ChefHomePage(loggedInChefID));
    }

}