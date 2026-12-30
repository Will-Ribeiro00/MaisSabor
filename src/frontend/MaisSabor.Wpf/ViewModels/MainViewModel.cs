using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MaisSabor.Wpf.Services.Dialog;
using MaisSabor.Wpf.Services.Navigation;
using MaisSabor.Wpf.Services.Toast;

namespace MaisSabor.Wpf.ViewModels;

public partial class MainViewModel : ObservableObject
{
    public INavigationService Navigation { get; }
    public IDialogService Dialog { get; }
    public IToastService Toast { get; }

    public MainViewModel(INavigationService navigation, IDialogService dialog, IToastService toastService)
    {
        Navigation = navigation;
        Dialog = dialog;
        Toast = toastService;

        Navigation.NavigateTo<HomeViewModel>();
    }

    [RelayCommand]
    private async Task GoHome()
    {
        if (Navigation.CurrentViewModel is not null && !await Navigation.CurrentViewModel.CanLeave())
            return;

        Navigation.NavigateTo<HomeViewModel>();
    }
}
