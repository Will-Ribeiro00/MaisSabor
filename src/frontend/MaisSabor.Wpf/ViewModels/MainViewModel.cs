using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MaisSabor.Wpf.Services.Navigation;
using MaisSabor.Wpf.Services.Toast;

namespace MaisSabor.Wpf.ViewModels;

public partial class MainViewModel : ObservableObject
{
    public INavigationService Navigation { get; }
    public IToastService Toast { get; }

    public MainViewModel(INavigationService navigation, IToastService toastService)
    {
        Navigation = navigation;
        Toast = toastService;

        Navigation.NavigateTo<HomeViewModel>();
    }

    [RelayCommand]
    private void GoHome()
    {
        Navigation.NavigateTo<HomeViewModel>();
    }
}
