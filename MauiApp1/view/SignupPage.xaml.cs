using MauiApp1.apiCalls;
using MauiApp1.viewModel;
using models.Dtos;

namespace MauiApp1;

public partial class SignupPage : ContentPage
{
    public UserAppRelatedInfoDto player= new UserAppRelatedInfoDto();

    public SignupPage(Guid Id)
	{
        player.Id = Id;
        InitializeComponent();
        BindingContext= new signUpPageViewModel(player);
    }


}