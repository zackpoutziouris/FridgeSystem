using FridgeSystem2.Models;
using SQLite;
using System;
using System.Linq;
using Microsoft.Maui.Controls;

namespace FridgeSystem2
{
    public partial class ChefViewNotifications : ContentPage
    {
        private string loggedInChefID;

        public ChefViewNotifications(string chefID)
        {
            InitializeComponent();
            this.loggedInChefID = chefID;
        }

        // This runs when the page is appearing to load the notifications
        protected override void OnAppearing()
        {
            base.OnAppearing();
            LoadNotifications();
        }

        // Load notifications from the database
        private void LoadNotifications()
        {
            using (var db = new SQLiteConnection(AppDatabase.DbPath))
            {
                // Get all notifications for the logged-in chef
                var notifications = db.Table<Notifications>()
                                      .Where(n => n.ChefID == loggedInChefID)
                                      .ToList();

                // Bind the notifications to the ListView
                NotificationsListView.ItemsSource = notifications;
            }
        }

        // Handle click on a notification item (optional)
        private void OnNotificationSelected(object sender, SelectedItemChangedEventArgs e)
        {
            var selectedNotification = e.SelectedItem as Notifications;
            if (selectedNotification != null)
            {
                // Example: Display notification details or handle any other logic
                // For now, we'll just deselect the item
                ((ListView)sender).SelectedItem = null;
            }
        }

        // Clear all notifications for the current chef
        private async void OnClearNotificationsClicked(object sender, EventArgs e)
        {
            using (var db = new SQLiteConnection(AppDatabase.DbPath))
            {
                // Delete all notifications for the logged-in chef
                db.Table<Notifications>().Delete(n => n.ChefID == loggedInChefID);

                // Reload notifications after clearing
                LoadNotifications();
            }

            await DisplayAlert("Success", "All notifications have been cleared.", "OK");
        }

        // Navigate back to ChefHomePage
        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ChefHomePage(loggedInChefID));
        }
    }
}
