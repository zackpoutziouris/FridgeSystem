using FridgeSystem2.Models;
using Microsoft.Maui.Platform;
using SQLite;

namespace FridgeSystem2
{
    public partial class MainPage : ContentPage
    {
        public string dbPath;
        public string internalFilePath;
        public string externalFilePath;

        public MainPage()
        {
            InitializeComponent();
            LoadDataAsync();
        }

        private async void LoadDataAsync()
        {
            // Ensure files are copied to a writable location
            dbPath = await CopyFileToAppStorageAsync("fridge-db.db");
            internalFilePath = await CopyFileToAppStorageAsync("internal_config.txt");
            externalFilePath = await CopyFileToAppStorageAsync("rear_config.txt");

            AppDatabase.DbPath = dbPath;  // Store the dbPath in the singleton
            AppDatabase.InternalConfigPath = internalFilePath;
            AppDatabase.RearConfigPath = externalFilePath;
        }

        private async Task<string> CopyFileToAppStorageAsync(string fileName)
        {
            string targetPath = Path.Combine(FileSystem.AppDataDirectory, fileName);

            try
            {
                // Check if the file already exists in the app's storage
                if (!File.Exists(targetPath))
                {
                    // If it doesn't exist, copy the file from the app package
                    using var stream = await FileSystem.OpenAppPackageFileAsync(fileName);
                    using var reader = new FileStream(targetPath, FileMode.Create, FileAccess.Write);
                    await stream.CopyToAsync(reader);

                    // Log the target path for debugging
                    Console.WriteLine($"File copied to: {targetPath}");
                }
                else
                {
                    // If the file already exists, do nothing (preserve the modified version)
                    Console.WriteLine($"File already exists at: {targetPath}");
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to copy {fileName}: {ex.Message}", "OK");
            }

            return targetPath;
        }

        // Navigate to AdminLoginPage when Admin App button is clicked
        private async void OnAdminAppClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new AdminLoginPage());
        }

        // Navigate to ChefLoginPage when Chef App button is clicked
        private async void OnChefAppClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new ChefLoginPage());
        }

        // Navigate to DriverLoginPage when Driver App button is clicked
        private async void OnDriverAppClicked(object sender, EventArgs e)
        {
            await Navigation.PushAsync(new DriverLoginPage());
        }

        // Navigate based on rear_config.txt contents
        private async void OnRearDoorAppClicked(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(externalFilePath))
                {
                    await DisplayAlert("Error", "Rear configuration file not found.", "OK");
                    await Navigation.PushAsync(new RearConfigPage());
                    return;
                }

                string chefIDText = await File.ReadAllTextAsync(externalFilePath);
                chefIDText = chefIDText.Trim(); // Remove extra spaces/newlines

                using (var db = new SQLiteConnection(AppDatabase.DbPath))
                {
                    var chef = db.Table<Chef>().FirstOrDefault(c => c.ChefID == chefIDText);

                    if (chef != null)
                    {
                        // Chef ID found, navigate to RearHomePage
                        await Navigation.PushAsync(new RearHomePage(chefIDText));
                    }
                    else
                    {
                        // Chef ID not found, navigate to RearConfigPage
                        await Navigation.PushAsync(new RearConfigPage());
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to check rear configuration: {ex.Message}", "OK");
            }
        }

        // Navigate based on rear_config.txt contents
        private async void OnInternalDoorAppClicked(object sender, EventArgs e)
        {
            try
            {
                if (!File.Exists(internalFilePath))
                {
                    await DisplayAlert("Error", "Internal configuration file not found.", "OK");
                    await Navigation.PushAsync(new InternalConfigPage());
                    return;
                }

                string chefIDText = await File.ReadAllTextAsync(internalFilePath);
                chefIDText = chefIDText.Trim(); // Remove extra spaces/newlines

                using (var db = new SQLiteConnection(AppDatabase.DbPath))
                {
                    var chef = db.Table<Chef>().FirstOrDefault(c => c.ChefID == chefIDText);

                    if (chef != null)
                    {
                        // Chef ID found, navigate to InternalHomePage
                        await Navigation.PushAsync(new InternalHomePage(chefIDText));
                    }
                    else
                    {
                        // Chef ID not found, navigate to InternalConfigPage
                        await Navigation.PushAsync(new InternalConfigPage());
                    }
                }
            }
            catch (Exception ex)
            {
                await DisplayAlert("Error", $"Failed to check rear configuration: {ex.Message}", "OK");
            }
        }

        // Close the system when Close System button is clicked
        private void OnCloseSystemClicked(object sender, EventArgs e)
        {
            Environment.Exit(0); // This will close the app
        }

    }

}
