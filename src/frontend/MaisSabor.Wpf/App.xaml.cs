using MaisSabor.Application;
using MaisSabor.Infrastructure;
using MaisSabor.Infrastructure.Migrations;
using MaisSabor.Wpf.Services.Dialog;
using MaisSabor.Wpf.Services.Navigation;
using MaisSabor.Wpf.Services.Toast;
using MaisSabor.Wpf.ViewModels;
using Microsoft.Extensions.DependencyInjection;
using System.Windows;

namespace MaisSabor.Wpf;

public partial class App : System.Windows.Application
{
    private readonly ServiceProvider _serviceProvider;

    public App()
    {
        var services = new ServiceCollection();

        services.AddApplication();
        services.AddInfrastructure();

        services.AddSingleton<INavigationService, NavigationService>();
        services.AddSingleton<IDialogService, DialogService>();
        services.AddSingleton<IToastService, ToastService>();
        services.AddTransient<HomeViewModel>();
        services.AddTransient<ProductsViewModel>();
        services.AddSingleton<MainViewModel>();
        services.AddSingleton<MainWindow>();

        _serviceProvider = services.BuildServiceProvider();
    }

    protected override void OnStartup(StartupEventArgs e)
    {
        base.OnStartup(e);

        MigrateDatabase();

        var mainWindow = _serviceProvider.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }

    protected override void OnExit(ExitEventArgs e)
    {
        _serviceProvider.Dispose();

        base.OnExit(e);
    }

    private void MigrateDatabase()
    {
        using var scope = _serviceProvider.CreateScope();
        
        DatabaseMigration.Migrate(scope.ServiceProvider);
    }
}

