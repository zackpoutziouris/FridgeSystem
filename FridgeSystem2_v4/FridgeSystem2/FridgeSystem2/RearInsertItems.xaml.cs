using System;
using System.Collections.Generic;
using System.Linq;
using FridgeSystem2.Models;
using SQLite;
using Microsoft.Maui.Controls;

namespace FridgeSystem2
{
    public partial class RearInsertItems : ContentPage
    {
        private string chefID;
        private int activeBuyOrderID;
        private List<ItemEntry> itemEntries; // List to store entered items

        public RearInsertItems(string chefID, int activeBuyOrderID)
        {
            InitializeComponent();
            this.chefID = chefID;
            this.activeBuyOrderID = activeBuyOrderID;
            itemEntries = new List<ItemEntry>(); // Initialize list
        }

        // Event handler for "Add Item" button
        private async void OnAddItemClicked(object sender, EventArgs e)
        {
            string itemName = ItemNameEntry.Text;
            string expirationDateStr = ExpirationDateEntry.Text;
            string quantityStr = QuantityEntry.Text;

            if (string.IsNullOrEmpty(itemName) || string.IsNullOrEmpty(expirationDateStr) || string.IsNullOrEmpty(quantityStr))
            {
                await DisplayAlert("Error", "All fields must be filled out.", "OK");
                return;
            }

            // Enforce strict YYYY-MM-DD format using regex
            if (!System.Text.RegularExpressions.Regex.IsMatch(expirationDateStr, @"^\d{4}-\d{2}-\d{2}$"))
            {
                await DisplayAlert("Error", "Expiration date must be in YYYY-MM-DD format (e.g., 2025-01-01).", "OK");
                return;
            }

            if (!DateTime.TryParseExact(expirationDateStr, "yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture, System.Globalization.DateTimeStyles.None, out DateTime expirationDate) || expirationDate <= DateTime.Now)
            {
                await DisplayAlert("Error", "Expiration date must be in the correct format (YYYY-MM-DD) and be a future date.", "OK");
                return;
            }

            if (!int.TryParse(quantityStr, out int quantity) || quantity <= 0)
            {
                await DisplayAlert("Error", "Quantity must be a positive integer.", "OK");
                return;
            }

            // Check if item already exists in the list with the same name and expiration date
            var existingItem = itemEntries.FirstOrDefault(i => i.ItemName == itemName && i.ExpirationDate == expirationDateStr);
            if (existingItem != null)
            {
                existingItem.ItemQuantity += quantity; // Update quantity
            }
            else
            {
                itemEntries.Add(new ItemEntry
                {
                    ItemName = itemName,
                    ExpirationDate = expirationDateStr,
                    ItemQuantity = quantity
                });
            }

            // Clear text boxes
            ItemNameEntry.Text = string.Empty;
            ExpirationDateEntry.Text = string.Empty;
            QuantityEntry.Text = string.Empty;

            // Display success message
            await DisplayAlert("Success", "Item successfully added!", "OK");
        }

        // Event handler for "Finish Inserting Items" button
        private async void OnFinishInsertingItemsClicked(object sender, EventArgs e)
        {
            if (!itemEntries.Any())
            {
                await DisplayAlert("Error", "No items added.", "OK");
                return;
            }

            var db = new SQLiteConnection(AppDatabase.DbPath);

            // Retrieve existing ActiveOrderItems for the current Buy Order
            var activeOrderItems = db.Table<ActiveOrderItems>()
                .Where(a => a.ActiveBuyOrderID == activeBuyOrderID).ToList();

            // Retrieve the ActiveBuyOrder
            var activeBuyOrder = db.Table<ActiveBuyOrders>()
                .FirstOrDefault(a => a.ActiveBuyOrderID == activeBuyOrderID);

            if (activeBuyOrder == null)
            {
                await DisplayAlert("Error", "The specified buy order does not exist.", "OK");
                return;
            }

            // Retrieve the corresponding CompletedBuyOrder
            var completedBuyOrder = db.Table<CompletedBuyOrders>()
                .FirstOrDefault(c => c.CompletedBuyOrderID == activeBuyOrderID);

            // Insert CompletedBuyOrder if it doesn't exist
            if (completedBuyOrder == null)
            {
                db.Insert(new CompletedBuyOrders
                {
                    CompletedBuyOrderID = activeBuyOrderID,
                    ChefID = chefID,
                    OrderDate = activeBuyOrder.OrderDate,
                    SupplierName = activeBuyOrder.SupplierName,
                    RestaurantAddress = activeBuyOrder.RestaurantAddress
                });
            }

            // Insert items into CompletedOrderItems
            foreach (var activeOrderItem in activeOrderItems)
            {
                // Check if the item exists in the local data structure (itemEntries)
                var matchingItem = itemEntries.FirstOrDefault(i => i.ItemName == activeOrderItem.ItemName);

                // If the item exists in itemEntries, use its quantity; otherwise, default to 0
                int quantityDelivered = matchingItem != null ? matchingItem.ItemQuantity : 0;

                // Insert or update row in CompletedOrderItems table
                db.Execute("INSERT INTO CompletedOrderItems (completedBuyOrderID, itemName, itemQuantity, quantityDelivered) VALUES (?, ?, ?, ?)",
                    activeBuyOrderID, activeOrderItem.ItemName, activeOrderItem.ItemQuantity.ToString(), quantityDelivered.ToString());
            }

            // Insert missing items from itemEntries that don't exist in ActiveOrderItems
            foreach (var item in itemEntries)
            {
                var existingActiveOrderItem = activeOrderItems.FirstOrDefault(a => a.ItemName == item.ItemName);

                if (existingActiveOrderItem == null)
                {
                    // Item is not in ActiveOrderItems, so insert it into CompletedOrderItems
                    db.Execute("INSERT INTO CompletedOrderItems (completedBuyOrderID, itemName, itemQuantity, quantityDelivered) VALUES (?, ?, ?, ?)",
                        activeBuyOrderID, item.ItemName, "0", item.ItemQuantity.ToString());
                }
            }

            // Insert items from itemEntries into FridgeItems using raw SQL
            foreach (var item in itemEntries)
            {
                // Check if the item already exists in the FridgeItems table
                var existingItem = db.Table<FridgeItems>()
                    .FirstOrDefault(f => f.ItemName == item.ItemName && f.ExpirationDate == item.ExpirationDate && f.ChefID == chefID);

                if (existingItem != null)
                {
                    // If item exists, update the quantity by adding the entered quantity
                    string updateQuery = "UPDATE FridgeItems SET ItemQuantity = ItemQuantity + ? WHERE ItemName = ? AND ExpirationDate = ? AND ChefID = ?";
                    db.Execute(updateQuery, item.ItemQuantity, item.ItemName, item.ExpirationDate, chefID);
                }
                else
                {
                    // If item doesn't exist, insert a new row
                    string insertQuery = "INSERT INTO FridgeItems (ItemName, ExpirationDate, ChefID, ItemQuantity, HasBeenAddedToHealthDocument, Threshold) " +
                                         "VALUES (?, ?, ?, ?, ?, ?)";
                    db.Execute(insertQuery, item.ItemName, item.ExpirationDate, chefID, item.ItemQuantity, 1, 1);
                }
            }

            // Check for incorrect deliveries by comparing itemQuantity and quantityDelivered
            var completedOrderItems = db.Table<CompletedOrderItems>()
                .Where(c => c.CompletedBuyOrderID == activeBuyOrderID).ToList();

            bool incorrectDelivery = completedOrderItems.Any(c =>
                int.TryParse(c.ItemQuantity, out int itemQuantity) &&
                int.TryParse(c.QuantityDelivered, out int quantityDelivered) &&
                itemQuantity != quantityDelivered);

            // Insert notification for the delivery status
            db.Insert(new Notifications
            {
                DateOfNotification = DateTime.Now.ToString("yyyy-MM-dd"),
                NotificationMessage = incorrectDelivery
                    ? $"Buy order with ID {activeBuyOrderID} has an incorrect delivery"
                    : $"Buy order with ID {activeBuyOrderID} delivered correctly",
                ChefID = chefID
            });

            // Delete from ActiveOrderItems and ActiveBuyOrders after processing
            db.Table<ActiveOrderItems>().Where(a => a.ActiveBuyOrderID == activeBuyOrderID).Delete();
            db.Table<ActiveBuyOrders>().Where(a => a.ActiveBuyOrderID == activeBuyOrderID).Delete();

            // Display success message and navigate back
            await DisplayAlert("Success", "Items successfully processed and buy order completed.", "OK");
            await Navigation.PushAsync(new RearDoorOpened(File.ReadAllText(AppDatabase.RearConfigPath).Trim()));
        }


        // Event handler for Back button click
        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new RearDoorOpened(File.ReadAllText(AppDatabase.RearConfigPath).Trim()));
        }

    }

    public class ItemEntry
    {
        public string ItemName { get; set; }
        public string ExpirationDate { get; set; }
        public int ItemQuantity { get; set; }
    }
}
