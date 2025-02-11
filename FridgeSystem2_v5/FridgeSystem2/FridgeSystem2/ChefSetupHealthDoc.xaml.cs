using SQLite;
using System;
using System.Linq;
using FridgeSystem2.Models;

namespace FridgeSystem2;

public partial class ChefSetupHealthDoc : ContentPage
{
    private string loggedInChefID;

    public ChefSetupHealthDoc(string chefID)
    {
        InitializeComponent();
        this.loggedInChefID = chefID;
        CheckExistingHealthDocSetup();
    }

    // Check if there's an existing HealthDocSetup for the logged-in chef
    private async void CheckExistingHealthDocSetup()
    {
        try
        {
            using (var db = new SQLiteConnection(AppDatabase.DbPath))
            {
                var existingDoc = db.Table<HealthDocSetup>().FirstOrDefault(x => x.ChefID == loggedInChefID);

                if (existingDoc != null)
                {
                    // Display a popup asking whether to overwrite the existing health document setup
                    bool result = await DisplayAlert(
                        "Health Document Found",
                        $"You already have a health document setup with start date: {existingDoc.StartDate} and end date: {existingDoc.EndDate}. Do you want to overwrite this?",
                        "Yes", "No");

                    if (result)
                    {
                        // Delete the existing record
                        db.Delete(existingDoc);
                        // Proceed to the setup page (which will allow a new entry)
                        SetUpHealthDocForm();
                    }
                    else
                    {
                        // Navigate back to ChefHomePage
                        await Navigation.PushAsync(new ChefHomePage(loggedInChefID));
                    }
                }
                else
                {
                    // No existing document, proceed with setup form
                    SetUpHealthDocForm();
                }
            }
        }
        catch (Exception ex)
        {
            // Handle errors
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    // Set up the health document form
    private void SetUpHealthDocForm()
    {
        // Display the form to input startDate and endDate
        startDateEntry.IsVisible = true;
        endDateEntry.IsVisible = true;
        setupHealthDocButton.IsVisible = true;
    }

    // Handle "Setup Health Document" button click
    private async void OnSetupHealthDocButtonClicked(object sender, EventArgs e)
    {
        string startDateText = startDateEntry.Text?.Trim();
        string endDateText = endDateEntry.Text?.Trim();

        if (string.IsNullOrEmpty(startDateText) || string.IsNullOrEmpty(endDateText))
        {
            await DisplayAlert("Error", "Please enter both start date and end date.", "OK");
            return;
        }

        // Validate date format and logic
        DateTime startDate;
        DateTime endDate;

        if (!DateTime.TryParse(startDateText, out startDate) || !DateTime.TryParse(endDateText, out endDate))
        {
            await DisplayAlert("Error", "Please enter valid date values.", "OK");
            return;
        }

        if (startDate < DateTime.Today)
        {
            await DisplayAlert("Error", "Start date cannot be before today.", "OK");
            return;
        }

        if (endDate <= startDate)
        {
            await DisplayAlert("Error", "End date must be after the start date.", "OK");
            return;
        }

        try
        {
            using (var db = new SQLiteConnection(AppDatabase.DbPath))
            {
                // Insert the new health document setup into the database
                var newHealthDoc = new HealthDocSetup
                {
                    ChefID = loggedInChefID,
                    StartDate = startDate.ToString("yyyy-MM-dd"),
                    EndDate = endDate.ToString("yyyy-MM-dd")
                };
                db.Insert(newHealthDoc);

                // Insert a notification for the health document setup
                var newNotification = new Notifications
                {
                    ChefID = loggedInChefID,
                    DateOfNotification = DateTime.Today.ToString("yyyy-MM-dd"),
                    NotificationMessage = $"Health document setup with start date: {startDate.ToString("yyyy-MM-dd")} and end date: {endDate.ToString("yyyy-MM-dd")}"
                };
                db.Insert(newNotification);

                // Show a success message
                await DisplayAlert("Success", "Health document setup completed.", "OK");

                // Navigate to ChefHomePage
                await Navigation.PushAsync(new ChefHomePage(loggedInChefID));
            }
        }
        catch (Exception ex)
        {
            await DisplayAlert("Error", ex.Message, "OK");
        }
    }

    // Handle "Back" button click to navigate to ChefHomePage
    private async void OnBackButtonClicked(object sender, EventArgs e)
    {
        await Navigation.PushAsync(new ChefHomePage(loggedInChefID));
    }
}
