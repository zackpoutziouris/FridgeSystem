namespace ChefClient;

public partial class RegisterPage : ContentPage
{
	public RegisterPage()
	{
		InitializeComponent();
	}

    private async void RegisterButton_Clicked(object sender, EventArgs e)
	{
        string inputUsername = usernameEntry.Text.Trim();
        string inputPassword = passwordEntry.Text;

        var user = new User
        {
            Username = usernameEntry.Text,
            Password = PasswordManager.HashPassword(passwordEntry.Text)
        };

        //Checks user doesn't already exist
        var retrievedUser = await DatabaseManager.RetrieveUser(inputUsername);
        if(retrievedUser != null)
        {
            await DisplayAlert("Error", "There is already a user with this username. Please enter a different username.", "OK");
            return;
        }

        //Saves user
        var result = await DatabaseManager.SaveUser(user);
        if (result > 0)
        {
            await DisplayAlert("Success", "Registration complete!", "OK");
        }
        else
        {
            await DisplayAlert("Failure", "Registration was unsuccessful", "OK");
        }
    }
}