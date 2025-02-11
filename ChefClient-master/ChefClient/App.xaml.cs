namespace ChefClient
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new AppShell();

            // Ensure the database is initialized asynchronously before showing the main page
            Task.Run(async () => await DatabaseManager.InitializeDatabaseAsync()).Wait();
        }
    }
}
