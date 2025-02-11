using FridgeSystem2.Models;
using SQLite;

namespace FridgeSystem2
{
    public partial class ChefViewActiveBuyOrders : ContentPage
    {
        private string loggedInChefID;

        public ChefViewActiveBuyOrders(string chefID)
        {
            InitializeComponent();
            this.loggedInChefID = chefID;
            LoadActiveBuyOrders();
        }

        private void LoadActiveBuyOrders()
        {
            var db = new SQLiteConnection(AppDatabase.DbPath);

            // Retrieve all active buy orders for the logged-in chefID
            var activeBuyOrders = db.Table<ActiveBuyOrders>()
                .Where(a => a.ChefID == loggedInChefID)
                .ToList();

            // Create a list to hold the combined data of ActiveBuyOrders and their corresponding ActiveOrderItems
            var combinedData = new List<object>();

            // Loop through each active buy order
            foreach (var order in activeBuyOrders)
            {
                // Retrieve corresponding active order items
                var activeOrderItems = db.Table<ActiveOrderItems>()
                    .Where(ai => ai.ActiveBuyOrderID == order.ActiveBuyOrderID)
                    .ToList();

                // Add the active buy order and its corresponding items to the combined list
                combinedData.Add(new
                {
                    BuyOrder = order,
                    ActiveOrderItems = activeOrderItems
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
}
