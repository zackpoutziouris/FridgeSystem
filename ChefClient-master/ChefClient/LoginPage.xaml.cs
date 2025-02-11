namespace ChefClient;

public partial class LoginPage : ContentPage
{
	public LoginPage()
	{
		InitializeComponent();
	}

    private async void LoginButton_Clicked(object sender, EventArgs e)
    {
        string inputUsername = usernameEntry.Text.Trim();
        string inputPassword = passwordEntry.Text;

        User retrievedUser = await DatabaseManager.RetrieveUser(inputUsername);
        if (retrievedUser == null)
        {
            await DisplayAlert("Error", "User not found.", "OK");
            return;
        }
        if (!PasswordManager.VerifyPassword(inputPassword, retrievedUser.Password))
        {
            await DisplayAlert("Error", "Incorrect password.", "OK");
        }
        else
        {
            await DisplayAlert("Success", "You have successfully logged in!", "OK");
            await Shell.Current.GoToAsync("//HomePage"); //Set Home Page as new Navigation root
        }
    }

    private async void OnRegisterTapped(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new RegisterPage());
    }
}