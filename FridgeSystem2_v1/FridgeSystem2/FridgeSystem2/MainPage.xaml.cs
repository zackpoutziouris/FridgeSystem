using FridgeSystem2.Models;
using Microsoft.Maui.Platform;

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

        // Close the system when Close System button is clicked
        private void OnCloseSystemClicked(object sender, EventArgs e)
        {
            Environment.Exit(0); // This will close the app
        }

    }

}
