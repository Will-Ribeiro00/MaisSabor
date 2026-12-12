using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MaisSabor.Wpf.Services.Navigation;

namespace MaisSabor.Wpf.ViewModels;

public partial class MainViewModel : ObservableObject
{
    public INavigationService Navigation { get; }

    public MainViewModel(INavigationService navigation)
    {
        Navigation = navigation;
        Navigation.NavigateTo<HomeViewModel>();
    }

    [RelayCommand]
    private void GoHome()
    {
        Navigation.NavigateTo<HomeViewModel>();
    }
}
