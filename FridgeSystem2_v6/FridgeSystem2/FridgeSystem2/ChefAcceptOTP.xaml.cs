using FridgeSystem2.Models;
using SQLite;
using System;
using System.Collections.ObjectModel;
using System.Linq;

namespace FridgeSystem2;

public partial class ChefAcceptOTP : ContentPage
{
    private string loggedInChefID;
    private ObservableCollection<OTPRequests> otpRequests = new();

    public ChefAcceptOTP(string chefID)
    {
        InitializeComponent();
        this.loggedInChefID = chefID;
        LoadOtpRequests();
    }

    private void LoadOtpRequests()
    {
        using (var db = new SQLiteConnection(AppDatabase.DbPath))
        {
            // Get OTP Requests where chefID matches and accepted = 0
            var requests = db.Table<OTPRequests>()
                             .Where(r => r.ChefID == loggedInChefID && r.Accepted == 0)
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

    private void OnAcceptOtpClicked(object sender, EventArgs e)
    {
        if (int.TryParse(OtpRequestEntry.Text, out int enteredOtpRequestID))
        {
            using (var db = new SQLiteConnection(AppDatabase.DbPath))
            {
                // Check if the OTP request exists and is not yet accepted
                var otpRequest = db.Table<OTPRequests>()
                                   .FirstOrDefault(r => r.ChefID == loggedInChefID &&
                                                        r.OtpRequestID == enteredOtpRequestID &&
                                                        r.Accepted == 0);

                if (otpRequest != null)
                {
                    // Update the OTP request to accepted
                    otpRequest.Accepted = 1;
                    db.Update(otpRequest);

                    // Insert a notification
                    var notification = new Notifications
                    {
                        DateOfNotification = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                        NotificationMessage = $"OTP Request: {enteredOtpRequestID} accepted.",
                        ChefID = loggedInChefID
                    };
                    db.Insert(notification);

                    // Refresh the OTP requests list
                    LoadOtpRequests();

                    DisplayAlert("Success", "OTP Request Accepted", "OK");
                }
                else
                {
                    DisplayAlert("Error", "OTP Request not found or already accepted", "OK");
                }
            }
        }
        else
        {
            DisplayAlert("Error", "Invalid OTP Request ID", "OK");
        }
    }

    private void OnDeclineOtpClicked(object sender, EventArgs e)
    {
        if (int.TryParse(OtpRequestEntry.Text, out int enteredOtpRequestID))
        {
            using (var db = new SQLiteConnection(AppDatabase.DbPath))
            {
                // Check if the OTP request exists and is not yet accepted
                var otpRequest = db.Table<OTPRequests>()
                                   .FirstOrDefault(r => r.ChefID == loggedInChefID &&
                                                        r.OtpRequestID == enteredOtpRequestID &&
                                                        r.Accepted == 0);

                if (otpRequest != null)
                {
                    // Delete the OTP request
                    db.Delete(otpRequest);

                    // Insert a notification
                    var notification = new Notifications
                    {
                        DateOfNotification = DateTime.UtcNow.ToString("yyyy-MM-dd"),
                        NotificationMessage = $"OTP Request: {enteredOtpRequestID} declined.",
                        ChefID = loggedInChefID
                    };
                    db.Insert(notification);

                    // Refresh the OTP requests list
                    LoadOtpRequests();

                    DisplayAlert("Success", "OTP Request Declined and Deleted", "OK");
                }
                else
                {
                    DisplayAlert("Error", "OTP Request not found or already accepted", "OK");
                }
            }
        }
        else
        {
            DisplayAlert("Error", "Invalid OTP Request ID", "OK");
        }
    }

    private async void OnReturnHomeClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ChefHomePage(loggedInChefID));
    }
}
