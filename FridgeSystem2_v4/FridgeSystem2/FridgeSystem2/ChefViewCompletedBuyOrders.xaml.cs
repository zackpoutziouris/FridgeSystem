using FridgeSystem2.Models;
using SQLite;

namespace FridgeSystem2;

public partial class ChefViewCompletedBuyOrders : ContentPage
{
    private string loggedInChefID;

    public ChefViewCompletedBuyOrders(string chefID)
    {
        InitializeComponent();
        this.loggedInChefID = chefID;
        LoadCompletedBuyOrders();
    }

    private void LoadCompletedBuyOrders()
    {
        var db = new SQLiteConnection(AppDatabase.DbPath);

        // Retrieve all completed buy orders for the logged-in chefID
        var completedBuyOrders = db.Table<CompletedBuyOrders>()
            .Where(c => c.ChefID == loggedInChefID)
            .ToList();

        // Create a list to hold the combined data of CompletedBuyOrders and their corresponding CompletedOrderItems
        var combinedData = new List<object>();

        // Loop through each completed buy order
        foreach (var order in completedBuyOrders)
        {
            // Retrieve corresponding completed order items
            var completedOrderItems = db.Table<CompletedOrderItems>()
                .Where(ci => ci.CompletedBuyOrderID == order.CompletedBuyOrderID)
                .ToList();

            // Add the completed buy order and its corresponding items to the combined list
            combinedData.Add(new
            {
                BuyOrder = order,
                CompletedOrderItems = completedOrderItems
            });
        }

        // Set the ItemsSource for the ListView to the combined data
        OrdersListView.ItemsSource = combinedData;
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ChefHomePage(loggedInChefID));
    }

}
