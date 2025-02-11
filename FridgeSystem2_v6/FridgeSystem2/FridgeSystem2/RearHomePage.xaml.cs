using FridgeSystem2.Models;

namespace FridgeSystem2;

public partial class RearHomePage : ContentPage
{
    private string chefID; // Store the ChefID

    public RearHomePage(string chefID)
    {
        InitializeComponent();
        this.chefID = chefID;
    }

    // Navigate to RearOpenDoor Page
    private async void OnOpenRearDoorClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RearOpenDoor(chefID));
    }

    // Navigate to RearLoginPage
    private async void OnReconfigureRearDoorClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RearLoginPage(chefID));
    }

    // Navigate back to MainPage
    private async void OnCloseAppClicked(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync(); // Return to MainPage
    }
}
