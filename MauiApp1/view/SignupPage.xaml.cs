using MauiApp1.apiCalls;
using MauiApp1.viewModel;
using models.Dtos;

namespace MauiApp1;

public partial class SignupPage : ContentPage
{

    public SignupPage()
	{
        InitializeComponent();
        BindingContext= new signUpPageViewModel();
    }


}