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
    public partial class chooseEggViewModel: ObservableObject
    {
        public UserAppRelatedInfoDto player;
        public chooseEggViewModel(UserAppRelatedInfoDto player)
        {
            this.player = player;
        }
        [RelayCommand]
        public async Task choosedEgg(string eggBtn)
        {
            player.PetNum = int.Parse(eggBtn);
            await Application.Current.MainPage.Navigation.PushAsync(new taskAddition(player));
        }
    }
}
