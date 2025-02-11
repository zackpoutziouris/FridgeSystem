using FridgeSystem2.Models;
using SQLite;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace FridgeSystem2;

public partial class ChefDeleteOTP : ContentPage
{
    private string loggedInChefID;
    private ObservableCollection<OTPRequests> otpRequests = new();

    public ChefDeleteOTP(string chefID)
    {
        InitializeComponent();
        this.loggedInChefID = chefID;
        LoadAcceptedOtpRequests();
    }

    private void LoadAcceptedOtpRequests()
    {
        using (var db = new SQLiteConnection(AppDatabase.DbPath))
        {
            // Get OTP requests where chefID matches and accepted = 1
            var requests = db.Table<OTPRequests>()
                             .Where(r => r.ChefID == loggedInChefID && r.Accepted == 1)
                             .ToList();

            // Clear and update the observable collection
            otpRequests.Clear();
            foreach (var request in requests)
            {
                otpRequests.Add(request);
            }

            // Bind the list to CollectionView
            OtpRequestsList.ItemsSource = otpRequests;
        }
    }

    private void OnDeleteOtpClicked(object sender, EventArgs e)
    {
        if (int.TryParse(OtpRequestEntry.Text, out int enteredOtpRequestID))
        {
            using (var db = new SQLiteConnection(AppDatabase.DbPath))
            {
                // Check if the OTP request exists and is accepted
                var otpRequest = db.Table<OTPRequests>()
                                   .FirstOrDefault(r => r.ChefID == loggedInChefID &&
                                                        r.OtpRequestID == enteredOtpRequestID &&
                                                        r.Accepted == 1);

                if (otpRequest != null)
                {
                    // Delete the OTP request
                    db.Delete(otpRequest);

                    // Insert a new notification
                    var notification = new Notifications
                    {
                        DateOfNotification = DateTime.UtcNow.ToString("yyyy-MM-dd"), // Format as YYYY-MM-DD
                        NotificationMessage = $"OTP request: {enteredOtpRequestID} deleted.",
                        ChefID = loggedInChefID
                    };
                    db.Insert(notification);

                    // Refresh the OTP requests list
                    LoadAcceptedOtpRequests();

                    DisplayAlert("Success", "OTP Request Deleted", "OK");
                }
                else
                {
                    DisplayAlert("Error", "OTP Request not found or not accepted", "OK");
                }
            }
        }
        else
        {
            DisplayAlert("Error", "Invalid OTP Request ID", "OK");
        }
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ChefHomePage(loggedInChefID));
    }
}
