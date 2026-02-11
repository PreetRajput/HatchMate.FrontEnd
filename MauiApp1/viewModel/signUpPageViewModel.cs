using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MauiApp1.apiCalls;
using models.Dtos;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace MauiApp1.viewModel
{
    public partial class signUpPageViewModel: ObservableObject
    {
        public UserAppRelatedInfoDto player= new();
        [ObservableProperty]
         string usernameEntry;
       
        [RelayCommand]
        async Task signUp()
        {

            player.Username = usernameEntry;
            await Application.Current.MainPage.Navigation.PushAsync(new chooseEgg(player));
        }
    }
}
