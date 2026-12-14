using CommunityToolkit.Mvvm.ComponentModel;
using MaisSabor.Wpf.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace MaisSabor.Wpf.Services.Navigation;

public partial class NavigationService(IServiceProvider serviceProvider) : ObservableObject, INavigationService
{
    private readonly IServiceProvider _serviceProvider = serviceProvider;
    private IServiceScope? _currentScope;

    [ObservableProperty]
    private ScreenViewModel? _currentViewModel;

    public void NavigateTo<TViewModel>() where TViewModel : ScreenViewModel
    {
        var newScope = _serviceProvider.CreateScope();
        var viewModel = newScope.ServiceProvider.GetRequiredService<TViewModel>();

        CurrentViewModel = viewModel;

        _currentScope?.Dispose();
        _currentScope = newScope;

        viewModel.OnNavigatedTo();
    }
}
