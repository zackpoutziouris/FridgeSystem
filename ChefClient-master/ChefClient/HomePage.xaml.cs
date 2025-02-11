namespace ChefClient;

public partial class HomePage : ContentPage
{
	public HomePage()
	{
		InitializeComponent();
	}

    private async void OnLogoutTapped(object sender, TappedEventArgs e)
    {
		bool response = await DisplayAlert("Logout", "Are you sure you would like to logout?", "Logout", "Cancel");

		if(response)
		{
            await Shell.Current.GoToAsync("//LoginPage"); //Set Login Page as new Navigation root
        }
    }

    private async void OnViewFridgeContentTapped(object sender, TappedEventArgs e)
    {
        await Navigation.PushAsync(new FridgeContentsPage());
    }
}