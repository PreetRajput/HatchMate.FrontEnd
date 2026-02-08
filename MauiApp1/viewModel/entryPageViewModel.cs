using CommunityToolkit.Mvvm.Input;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp1.viewModel
{
    public partial class entryPageViewModel
    {
        public const string auth_token = "auth_token";
        [RelayCommand]
        public async Task navToBody()
        {
            SecureStorage.Remove("auth_token");

            string token = await  SecureStorage.GetAsync(auth_token);

            if (!string.IsNullOrEmpty(token))
            {
                Application.Current.MainPage = new AppShell();
            }
            else
            {
                Application.Current.MainPage.Navigation.PushAsync(new MauiApp1.loginPage());
            }
        }
    }
}
