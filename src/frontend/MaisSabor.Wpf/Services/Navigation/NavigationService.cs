using CommunityToolkit.Mvvm.ComponentModel;
using MaisSabor.Wpf.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace MaisSabor.Wpf.Services.Navigation;

public partial class NavigationService(IServiceProvider serviceProvider) : ObservableObject, INavigationService
{
    private readonly IServiceProvider _serviceProvider = serviceProvider;

    [ObservableProperty]
    private ScreenViewModel? _currentViewModel;

    public void NavigateTo<TViewModel>() where TViewModel : ScreenViewModel
    {
        CurrentViewModel = _serviceProvider.GetRequiredService<TViewModel>();
    }
}
