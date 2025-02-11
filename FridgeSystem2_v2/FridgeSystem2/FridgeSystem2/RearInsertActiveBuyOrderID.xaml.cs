using FridgeSystem2.Models;
using SQLite;
using System;
using Microsoft.Maui.Controls;

namespace FridgeSystem2
{
    public partial class RearInsertActiveBuyOrderID : ContentPage
    {
        private string chefID;

        public RearInsertActiveBuyOrderID(string chefID)
        {
            InitializeComponent();
            this.chefID = chefID;
        }

        // Button click event handler for validating ActiveBuyOrderID
        private void OnValidateButtonClicked(object sender, EventArgs e)
        {
            string activeBuyOrderIDText = ActiveBuyOrderIDEntry.Text;

            // Validate that the ActiveBuyOrderID is not empty
            if (string.IsNullOrEmpty(activeBuyOrderIDText))
            {
                ErrorMessageLabel.Text = "Please enter an Active Buy Order ID.";
                return;
            }

            if (int.TryParse(activeBuyOrderIDText, out int activeBuyOrderID))
            {
                using (var db = AppDatabase.GetDatabaseConnection())
                {
                    // Query the ActiveBuyOrders table
                    var order = db.Table<ActiveBuyOrders>()
                                  .FirstOrDefault(o => o.ActiveBuyOrderID == activeBuyOrderID && o.ChefID == chefID);

                    if (order != null)
                    {
                        // If the order is found and chefID matches, navigate to RearInsertItems page
                        Navigation.PushAsync(new RearInsertItems(chefID, activeBuyOrderID));
                    }
                    else
                    {
                        // Show error message if order is not found or chefID doesn't match
                        ErrorMessageLabel.Text = "Incorrect Active Buy Order ID entered.";
                    }
                }
            }
            else
            {
                // Show error message if the input is not a valid number
                ErrorMessageLabel.Text = "Please enter a valid number for Active Buy Order ID.";
            }
        }

        // Button click event handler for going back to RearHomePage
        private async void OnBackButtonClicked(object sender, EventArgs e)
        {
            // Navigate back to RearDoorOpened
            await Navigation.PopAsync();
        }
    }
}
