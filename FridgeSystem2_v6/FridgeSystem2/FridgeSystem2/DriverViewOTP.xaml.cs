using FridgeSystem2.Models;
using SQLite;
using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.Maui.Controls;

namespace FridgeSystem2
{
    public partial class DriverViewOTP : ContentPage
    {
        private string loggedInDriverID;
        private static bool otpTimerExpired;
        private static ContentPage otpPopup;

        public DriverViewOTP(string driverID)
        {
            InitializeComponent();
            this.loggedInDriverID = driverID;
            LoadApprovedOTPRequests();
        }

        private void LoadApprovedOTPRequests()
        {
            using (var db = new SQLiteConnection(AppDatabase.DbPath))
            {
                var otpRequests = db.Table<OTPRequests>()
                    .Where(req => req.DriverID == loggedInDriverID && req.Accepted == 1)
                    .Select(req => new
                    {
                        req.OtpRequestID,
                        req.ChefID,
                        req.ActiveBuyOrderID,
                        DisplayText = $"Request ID: {req.OtpRequestID}  \nFridge ID: {req.ChefID}  \nActive Buy Order ID: {req.ActiveBuyOrderID}"
                    })
                    .ToList();

                otpRequestsListView.ItemsSource = otpRequests;
            }
        }

        private async void OnViewOTPClicked(object sender, EventArgs e)
        {
            string requestIDText = requestIDEntry.Text?.Trim();
            if (!int.TryParse(requestIDText, out int requestID))
            {
                await DisplayAlert("Error", "Please enter a valid numeric Request ID.", "OK");
                return;
            }

            using (var db = new SQLiteConnection(AppDatabase.DbPath))
            {
                var otpRequest = db.Table<OTPRequests>()
                    .FirstOrDefault(req => req.OtpRequestID == requestID && req.DriverID == loggedInDriverID && req.Accepted == 1);

                if (otpRequest == null)
                {
                    await DisplayAlert("Invalid Request", "Incorrect Request ID entered.", "OK");
                    return;
                }

                bool confirm = await DisplayAlert("Confirm",
                    $"Are you sure you want to view the OTP code for the rear door for Fridge ID: {otpRequest.ChefID}?\nYou will have 30 seconds to use it before a new random code is generated.",
                    "Yes", "No");

                if (!confirm)
                {
                    return;
                }

                var chef = db.Table<Chef>().FirstOrDefault(c => c.ChefID == otpRequest.ChefID);
                if (chef == null)
                {
                    await DisplayAlert("Error", "Chef information not found.", "OK");
                    return;
                }

                string otpCode = chef.ChefRearDoorOTP.ToString();

                // Show popup and start countdown timer
                await ShowCountdownPopupAsync(otpCode, otpRequest.ChefID, otpRequest.OtpRequestID);
            }
        }

        private async Task ShowCountdownPopupAsync(string otpCode, string chefID, int otpRequestID)
        {
            otpTimerExpired = false;

            Label countdownLabel = new Label
            {
                Text = $"Time remaining: 30 seconds",
                FontSize = 18,
                HorizontalOptions = LayoutOptions.Center,
                TextColor = Color.FromArgb("#333333") // Dark gray text for contrast
            };

            otpPopup = new ContentPage
            {
                BackgroundColor = Color.FromArgb("#D9D9D9"), // Light gray background
                Content = new Frame
                {
                    Padding = 20,
                    CornerRadius = 15,
                    BackgroundColor = Color.FromArgb("#F2F2F2"), // Light gray frame for readability
                    WidthRequest = 300,
                    HorizontalOptions = LayoutOptions.Center,
                    VerticalOptions = LayoutOptions.Center,
                    Content = new StackLayout
                    {
                        Spacing = 15,
                        HorizontalOptions = LayoutOptions.FillAndExpand,
                        VerticalOptions = LayoutOptions.Center,
                        Children =
                {
                    new Label
                    {
                        Text = "Rear Door OTP",
                        FontSize = 22,
                        FontAttributes = FontAttributes.Bold,
                        HorizontalOptions = LayoutOptions.Center,
                        TextColor = Color.FromArgb("#000000") // Black for maximum readability
                    },
                    new Label
                    {
                        Text = otpCode,
                        FontSize = 26,
                        FontAttributes = FontAttributes.Bold,
                        HorizontalOptions = LayoutOptions.Center,
                        TextColor = Color.FromArgb("#222222") // Very dark gray for contrast
                    },
                    countdownLabel,
                    new Button
                    {
                        Text = "Finish Using Code",
                        Command = new Command(() =>
                        {
                            otpTimerExpired = true;
                            CloseOTPAndGenerateNew(chefID, otpRequestID);
                        }),
                        BackgroundColor = Color.FromArgb("#B3B3B3"), // Medium gray background
                        TextColor = Color.FromArgb("#000000"), // Black text for visibility
                        CornerRadius = 10,
                        FontSize = 18,
                        WidthRequest = 200,
                        HorizontalOptions = LayoutOptions.Center
                    }
                }
                    }
                }
            };

            await Application.Current.MainPage.Navigation.PushModalAsync(otpPopup);

            // Start countdown
            await StartCountdownAsync(30, countdownLabel, chefID, otpRequestID);
        }


        private async Task StartCountdownAsync(int seconds, Label countdownLabel, string chefID, int otpRequestID)
        {
            while (seconds > 0 && !otpTimerExpired)
            {
                await Task.Delay(1000);
                seconds--;

                Application.Current.Dispatcher.Dispatch(() =>
                {
                    countdownLabel.Text = $"Time remaining: {seconds} seconds";
                });
            }

            if (!otpTimerExpired)
            {
                // After 30 seconds, generate a new OTP and delete the OTPRequest row
                await GenerateNewOTP(chefID);
                await DeleteOTPRequest(otpRequestID);
            }
        }


        private static async Task GenerateNewOTP(string chefID)
        {
            using (var db = new SQLiteConnection(AppDatabase.DbPath))
            {
                var chef = db.Table<Chef>().FirstOrDefault(c => c.ChefID == chefID);
                if (chef != null)
                {
                    chef.ChefRearDoorOTP = GenerateRandomOTP();
                    db.Update(chef);
                }
            }
        }

        private static int GenerateRandomOTP()
        {
            Random random = new Random();
            return random.Next(10000000, 99999999);
        }

        private static async Task CloseOTPAndGenerateNew(string chefID, int otpRequestID)
        {
            Application.Current.Dispatcher.Dispatch(async () =>
            {
                if (Application.Current.MainPage.Navigation.ModalStack.Contains(otpPopup))
                {
                    await Application.Current.MainPage.Navigation.PopModalAsync();
                    otpPopup = null; // Clear reference to the popup
                }
            });

            // Generate a new OTP when user clicks "Finish"
            await GenerateNewOTP(chefID);

            // Delete the OTP request row from OTPRequests table
            await DeleteOTPRequest(otpRequestID);

            // Reload the OTP requests after deletion
            var currentPage = Application.Current.MainPage.Navigation.NavigationStack.LastOrDefault();
            if (currentPage is DriverViewOTP driverViewOTP)
            {
                driverViewOTP.LoadApprovedOTPRequests();
            }
        }

        private static async Task DeleteOTPRequest(int otpRequestID)
        {
            using (var db = new SQLiteConnection(AppDatabase.DbPath))
            {
                var otpRequest = db.Table<OTPRequests>().FirstOrDefault(req => req.OtpRequestID == otpRequestID);
                if (otpRequest != null)
                {
                    db.Delete(otpRequest); // Delete the OTP request
                }
            }
        }


        private async void OnBackClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new DriverHomePage(loggedInDriverID));
        }
    }
}
