using MaisSabor.Wpf.ViewModels;

namespace MaisSabor.Wpf.Services.Navigation;

public interface INavigationService
{
    ScreenViewModel? CurrentViewModel { get; }
    void NavigateTo<TViewModel>() where TViewModel : ScreenViewModel;
}
