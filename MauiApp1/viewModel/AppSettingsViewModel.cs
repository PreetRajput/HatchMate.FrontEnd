using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp1.viewModel
{
    public partial class AppSettingsViewModel
    {
        public const string auth_token = "auth_token";

        [RelayCommand]
        public async Task logOut(loginPage page)
        {
            SecureStorage.Remove(auth_token);

            var check = await SecureStorage.GetAsync(auth_token);
            System.Diagnostics.Debug.WriteLine($"After remove: '{check}'");

            Application.Current.MainPage = new NavigationPage(page);

        }
    }
}
