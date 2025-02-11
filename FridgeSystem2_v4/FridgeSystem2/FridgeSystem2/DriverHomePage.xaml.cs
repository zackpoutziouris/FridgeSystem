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

}