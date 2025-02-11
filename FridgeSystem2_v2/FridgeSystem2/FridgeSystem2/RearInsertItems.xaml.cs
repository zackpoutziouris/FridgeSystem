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

            foreach (var item in itemEntries)
            {
                var fridgeItem = db.Table<FridgeItems>()
                    .FirstOrDefault(f => f.ChefID == chefID
                                     && f.ItemName == item.ItemName
                                     && f.ExpirationDate == item.ExpirationDate);

                if (fridgeItem != null)
                {
                    int newItemQuantity = fridgeItem.ItemQuantity + item.ItemQuantity;
                    db.Execute("UPDATE FridgeItems SET ItemQuantity = ? WHERE ChefID = ? AND ItemName = ? AND ExpirationDate = ?",
                               newItemQuantity, chefID, item.ItemName, item.ExpirationDate);
                }
                else
                {
                    db.Insert(new FridgeItems
                    {
                        ChefID = chefID,
                        ItemName = item.ItemName,
                        ExpirationDate = item.ExpirationDate,
                        ItemQuantity = item.ItemQuantity,
                        HasBeenAddedToHealthDocument = 1,
                        Threshold = 1
                    });
                }
            }

            // Process ActiveOrderItems and CompletedBuyOrders (similar logic but now using `itemEntries`)
            var activeOrderItems = db.Table<ActiveOrderItems>().Where(a => a.ActiveBuyOrderID == activeBuyOrderID).ToList();
            var activeBuyOrder = db.Table<ActiveBuyOrders>().FirstOrDefault(a => a.ActiveBuyOrderID == activeBuyOrderID);
            if (activeBuyOrder == null)
            {
                await DisplayAlert("Error", "The specified buy order does not exist.", "OK");
                return;
            }

            var completedBuyOrder = db.Table<CompletedBuyOrders>()
                .FirstOrDefault(c => c.CompletedBuyOrderID == activeBuyOrderID);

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

            foreach (var item in itemEntries)
            {
                var existingActiveOrderItem = activeOrderItems.FirstOrDefault(a => a.ItemName == item.ItemName);
                string quantityDelivered = existingActiveOrderItem != null ? item.ItemQuantity.ToString() : "0";

                db.Execute("INSERT INTO CompletedOrderItems (completedBuyOrderID, itemName, itemQuantity, quantityDelivered) VALUES (?, ?, ?, ?)",
    activeBuyOrderID, item.ItemName, item.ItemQuantity.ToString(), quantityDelivered);
            }

            // Check for incorrect deliveries
            var completedOrderItems = db.Table<CompletedOrderItems>().Where(c => c.CompletedBuyOrderID == activeBuyOrderID).ToList();
            bool incorrectDelivery = completedOrderItems.Any(c =>
                int.TryParse(c.ItemQuantity, out int itemQuantity) &&
                int.TryParse(c.QuantityDelivered, out int quantityDelivered) &&
                itemQuantity != quantityDelivered);

            db.Insert(new Notifications
            {
                DateOfNotification = DateTime.Now.ToString("yyyy-MM-dd"),
                NotificationMessage = incorrectDelivery
                    ? $"Buy order with ID {activeBuyOrderID} has an incorrect delivery"
                    : $"Buy order with ID {activeBuyOrderID} delivered correctly",
                ChefID = chefID
            });

            // Delete from ActiveOrderItems and ActiveBuyOrders
            db.Table<ActiveOrderItems>().Where(a => a.ActiveBuyOrderID == activeBuyOrderID).Delete();
            db.Table<ActiveBuyOrders>().Where(a => a.ActiveBuyOrderID == activeBuyOrderID).Delete();

            // Navigate back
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
