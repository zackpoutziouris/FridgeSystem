using FridgeSystem2.Models;
using SQLite;

namespace FridgeSystem2;

public partial class ChefCreateBuyOrderInsertItems : ContentPage
{
    private string loggedInChefID;
    private int buyOrderID;

    // Local data structure to store items
    private Dictionary<string, int> itemsDataStructure;

    public ChefCreateBuyOrderInsertItems(string chefID, int activeBuyOrderID)
    {
        InitializeComponent();
        this.loggedInChefID = chefID;
        this.buyOrderID = activeBuyOrderID;
        itemsDataStructure = new Dictionary<string, int>();
    }

    // Method to handle "Add to Buy Order" button click
    private void OnAddToBuyOrderClicked(object sender, EventArgs e)
    {
        string itemName = itemNameEntry.Text;
        if (int.TryParse(itemQuantityEntry.Text, out int itemQuantity) && !string.IsNullOrEmpty(itemName))
        {
            // Check if the item already exists in the data structure
            if (itemsDataStructure.ContainsKey(itemName))
            {
                // Update the existing item's quantity
                itemsDataStructure[itemName] += itemQuantity;
            }
            else
            {
                // Add new item to the data structure
                itemsDataStructure.Add(itemName, itemQuantity);
            }

            // Clear the input fields
            itemNameEntry.Text = string.Empty;
            itemQuantityEntry.Text = string.Empty;

            DisplayAlert("Item Added", $"{itemName} has been added to the order.", "OK");
        }
        else
        {
            DisplayAlert("Invalid Input", "Please enter a valid item name and quantity.", "OK");
        }
    }

    // Method to handle "Finish Adding to Buy Order" button click
    private async void OnFinishAddingToBuyOrderClicked(object sender, EventArgs e)
    {
        // Check if no items have been added to the data structure
        if (itemsDataStructure.Count == 0)
        {
            // Display a message if no items have been added
            await DisplayAlert("No Items Added", "You have not added anything to the buy order yet.", "OK");
            return; // Exit the method without continuing
        }

        using (var db = new SQLiteConnection(AppDatabase.DbPath))
        {
            foreach (var item in itemsDataStructure)
            {
                // Insert item into ActiveOrderItems table
                var activeOrderItem = new ActiveOrderItems
                {
                    ActiveBuyOrderID = buyOrderID,
                    ItemName = item.Key,
                    ItemQuantity = item.Value
                };
                db.Insert(activeOrderItem);
            }

            // Insert a row into the Notifications table
            var notification = new Notifications
            {
                DateOfNotification = DateTime.Now.ToString("yyyy-MM-dd"), // Store date as string in YYYY-MM-DD format
                NotificationMessage = $"Buy order with ID: {buyOrderID} created",
                ChefID = loggedInChefID
            };
            db.Insert(notification);

            // Clear the local data structure
            itemsDataStructure.Clear();

            // Display success message
            await DisplayAlert("Order Created", "Items have been added to the buy order.", "OK");

            // Navigate back to ChefHomePage
            await Navigation.PushAsync(new ChefHomePage(loggedInChefID));
        }
    }

    // Method to handle "Cancel Buy Order" button click
    private async void OnCancelBuyOrderClicked(object sender, EventArgs e)
    {
        using (var db = new SQLiteConnection(AppDatabase.DbPath))
        {
            // Delete the ActiveBuyOrder entry for this order
            var buyOrder = db.Table<ActiveBuyOrders>()
                             .FirstOrDefault(x => x.ActiveBuyOrderID == buyOrderID && x.ChefID == loggedInChefID);

            if (buyOrder != null)
            {
                db.Delete(buyOrder);
            }

            // Display success message
            await DisplayAlert("Buy Order Canceled", "The buy order has been canceled.", "OK");

            // Navigate back to ChefHomePage
            await Navigation.PushAsync(new ChefHomePage(loggedInChefID));
        }
    }
}
