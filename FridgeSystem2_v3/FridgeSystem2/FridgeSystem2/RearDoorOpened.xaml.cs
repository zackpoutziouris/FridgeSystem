using FridgeSystem2.Models;
namespace FridgeSystem2;

public partial class RearDoorOpened : ContentPage
{
    private string chefID;

    public RearDoorOpened(string chefID)
	{
		InitializeComponent();
        this.chefID = chefID;
    }

    private async void OnInsertItemsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RearInsertActiveBuyOrderID(chefID));  // Pass chefID to the next page
    }

    // Event handler for Back button click
    private async void OnBackClicked(object sender, EventArgs e)
    {
        // Navigate back to the RearHomePage
        await Navigation.PushAsync(new RearHomePage(File.ReadAllText(AppDatabase.RearConfigPath).Trim()));
    }

}