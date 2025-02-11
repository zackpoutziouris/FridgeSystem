namespace FridgeSystem2;

public partial class InternalHomePage : ContentPage
{
    private string chefID; // Store the ChefID

    public InternalHomePage(string chefID)
	{
		InitializeComponent();
        this.chefID = chefID;
    }

    // Navigate to InternalInsertRemove with chefID
    private async void OnInsertRemoveItemsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new InternalInsertRemove(chefID));
    }

    // Navigate to RearLoginPage
    private async void OnReconfigureInternalDoorClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new InternalLoginPage(chefID));
    }

    // Navigate back to MainPage
    private async void OnCloseAppClicked(object sender, EventArgs e)
    {
        await Navigation.PopToRootAsync(); // Return to MainPage
    }

}