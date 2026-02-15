using System.Diagnostics;

namespace MauiApp1
{
    public partial class App : Application
    {
        public App()
        {
            InitializeComponent();

            MainPage = new ContentPage(); // temporary blank page
            _ = InitializeEverything();
        }

        async Task InitializeEverything()
        {
            string token = await SecureStorage.GetAsync("auth_token");
            Debug.WriteLine(token);

            if (!string.IsNullOrEmpty(token))
                MainPage = new AppShell();
            else
                MainPage = new NavigationPage(new loginPage());
        }
    }
}
