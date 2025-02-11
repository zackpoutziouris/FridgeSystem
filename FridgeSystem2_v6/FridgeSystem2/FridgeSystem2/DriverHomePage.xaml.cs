using FridgeSystem2.Models;

namespace FridgeSystem2;

public partial class DriverHomePage : ContentPage
{
    private string loggedInDriverID;

    public DriverHomePage(string driverID)
	{
		InitializeComponent();
        this.loggedInDriverID = driverID;
    }

    private async void OnSendOTPClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new DriverSendOTP(loggedInDriverID));
    }

    private async void OnViewOTPClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new DriverViewOTP(loggedInDriverID));
    }

    private async void OnChangePassClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new DriverVerifyUser(loggedInDriverID));
    }

    // Navigate back to DriverLoginPage when "Log Out" is clicked
    private async void OnLogOutClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new DriverLoginPage());
    }

}