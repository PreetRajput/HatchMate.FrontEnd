using MauiApp1.model;
using MauiApp1.viewModel;
using Microsoft.Maui.Dispatching;

namespace MauiApp1;

public partial class Pet : ContentPage
{
    public Pet()
    {
        InitializeComponent();
        BindingContext = new PetViewModel();
    }
    protected override void OnAppearing()
    {
        base.OnAppearing();
       
        (BindingContext as PetViewModel)?.StartAnimationLoopCommand.Execute(null);
        (BindingContext as PetViewModel)?.getPetNameCommand.Execute(null);
    }

  




}
