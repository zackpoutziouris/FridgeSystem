using SQLite;
using System;
using Microsoft.Maui.Controls;
using FridgeSystem2.Models;

namespace FridgeSystem2
{
    public partial class ChefDeleteActiveBuyOrder : ContentPage
    {
        private string loggedInChefID;

        public ChefDeleteActiveBuyOrder(string chefID)
        {
            InitializeComponent();
            this.loggedInChefID = chefID;
        }

        // Event handler for "Delete Active Buy Order" button
        private async void OnDeleteActiveBuyOrderClicked(object sender, EventArgs e)
        {
            string activeBuyOrderIDStr = ActiveBuyOrderIDEntry.Text;

            if (string.IsNullOrEmpty(activeBuyOrderIDStr) || !int.TryParse(activeBuyOrderIDStr, out int activeBuyOrderID))
            {
                await DisplayAlert("Error", "Please enter a valid Active Buy Order ID.", "OK");
                return;
            }

            var db = new SQLiteConnection(AppDatabase.DbPath);

            // Check if the row exists
            var existingOrder = db.Table<ActiveBuyOrders>()
                .FirstOrDefault(a => a.ActiveBuyOrderID == activeBuyOrderID && a.ChefID == loggedInChefID);

            if (existingOrder != null)
            {
                // Delete the row if found
                db.Execute("DELETE FROM ActiveBuyOrders WHERE ActiveBuyOrderID = ? AND ChefID = ?", activeBuyOrderID, loggedInChefID);

                await DisplayAlert("Success", "Active Buy Order deleted successfully.", "OK");
            }
            else
            {
                await DisplayAlert("Error", "No row with matching Active Buy Order ID for current Chef ID.", "OK");
            }
        }

        // Event handler for "Back" button
        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ChefHomePage(loggedInChefID));
        }
    }
}
