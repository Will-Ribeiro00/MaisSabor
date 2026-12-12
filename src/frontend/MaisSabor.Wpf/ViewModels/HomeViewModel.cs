using CommunityToolkit.Mvvm.Input;
using MaisSabor.Wpf.Services.Navigation;

namespace MaisSabor.Wpf.ViewModels;

public partial class HomeViewModel(INavigationService navigationService) : ScreenViewModel
{
    private readonly INavigationService _navigationService = navigationService;
    public override string Title => "Início";

    [RelayCommand]
    private void GoToProducts()
    {
        _navigationService.NavigateTo<ProductsViewModel>();
    }
}
