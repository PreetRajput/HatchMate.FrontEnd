using MauiApp1.apiCalls;
using MauiApp1.viewModel;
using models.Dtos;

namespace MauiApp1;

public partial class chooseEgg : ContentPage
{
	public chooseEgg(UserAppRelatedInfoDto player)
	{
		InitializeComponent();
		BindingContext	= new chooseEggViewModel(player);
    }
	
}