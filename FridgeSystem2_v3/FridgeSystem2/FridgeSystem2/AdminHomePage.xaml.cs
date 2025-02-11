namespace FridgeSystem2;

public partial class AdminHomePage : ContentPage
{
    private int loggedInAdminID;

    public AdminHomePage(int adminID)
    {
        InitializeComponent();
        this.loggedInAdminID = adminID;
    }

    // Navigate to AdminCreateChefAccount page when button is clicked
    private async void OnCreateChefAccountClicked(object sender, EventArgs e)
    {
        // Navigate to the AdminCreateChefAccount page
        await Navigation.PushAsync(new AdminCreateChefAccount());
    }

    // Event handler for "View Chef Accounts" button
    private async void OnViewChefAccountsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AdminViewChefAccounts());
    }

    private async void OnChangeChefPasswordClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AdminChangeChefPass());
    }

    private async void OnDeleteChefAccountClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AdminDeleteChefAccount());
    }

    private async void OnViewDriverAccountsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AdminViewDriverAccounts());
    }

    private async void OnChangeDriverPasswordClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AdminChangeDriverPass());
    }

    private async void OnDeleteDriverAccountClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AdminDeleteDriverAccount());
    }

    private async void OnCreateAdminAccountClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AdminCreateAdminAccount());
    }

    private async void OnViewAdminAccountsClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AdminViewAdminAccounts());
    }

    private async void OnDeleteAdminAccountClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AdminDeleteAdminAccount(loggedInAdminID));
    }

    // Navigate back to AdminLoginPage when "Log Out" is clicked
    private async void OnLogOutClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new AdminLoginPage());
    }
}