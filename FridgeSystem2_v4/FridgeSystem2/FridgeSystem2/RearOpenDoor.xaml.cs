using SQLite;
using FridgeSystem2.Models;

namespace FridgeSystem2;

public partial class RearOpenDoor : ContentPage
{
    private string chefID;

    public RearOpenDoor(string chefID)
    {
        InitializeComponent();
        this.chefID = chefID;
    }

    private async void OnEnterOtpClicked(object sender, EventArgs e)
    {
        string enteredOtp = OtpEntry.Text?.Trim();

        if (string.IsNullOrEmpty(enteredOtp))
        {
            await DisplayAlert("Error", "Please enter an OTP.", "OK");
            return;
        }

        try
        {
            using (var db = new SQLiteConnection(AppDatabase.DbPath))
            {
                var chef = db.Table<Chef>().FirstOrDefault(c => c.ChefID == chefID);

                if (chef != null)
                {
                    bool isOtpCorrect = chef.ChefRearDoorOTP.ToString() == enteredOtp;

                    // Generate new OTP
                    int newOtp = new Random().Next(10000000, 99999999);
                    chef.ChefRearDoorOTP = newOtp;
                    db.Update(chef);

                    // Update rear_config.txt
                    if (File.Exists(AppDatabase.RearConfigPath))
                    {
                        await File.WriteAllTextAsync(AppDatabase.RearConfigPath, chefID);
                    }

                    if (isOtpCorrect)
                    {
                        await DisplayAlert("Success", $"OTP is correct. Rear door opened. A new OTP has been generated.", "OK");
                        await Navigation.PushAsync(new RearDoorOpened(chefID));
                    }
                    else
                    {
                        await DisplayAlert("Error", $"Incorrect OTP entered. A new OTP has been generated.", "OK");
                    }
                }
                else
                {
                    await DisplayAlert("Error", "Chef record not found.", "OK");
                }
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", $"An error occurred: {ex.Message}", "OK");
        }
    }

    private async void OnBackClicked(object sender, EventArgs e)
    {
        await Navigation.PopAsync(); // Go back to RearHomePage
    }
}
