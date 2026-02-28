using System.Diagnostics;

namespace MauiApp1
{
    public partial class App : Application
    {
        public IServiceProvider Services { get; set; }
        public App(IServiceProvider services)
        {
            Services = services;
            InitializeComponent();

            MainPage = new ContentPage(); // temporary blank page
            _ = InitializeEverything();
        }

        async Task InitializeEverything()
        {
            SecureStorage.Remove("auth_token");
            string token = await SecureStorage.GetAsync("auth_token");
            Debug.WriteLine("auth token be : ", token);

            if (!string.IsNullOrEmpty(token))
            {

                MainPage = new AppShell();
            }
            else
            {
                var page = Services.GetRequiredService<loginPage>();
                MainPage = new NavigationPage(page);
            }
        }
    }
}
