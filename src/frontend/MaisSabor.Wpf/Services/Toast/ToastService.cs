using CommunityToolkit.Mvvm.ComponentModel;
using System.Windows.Threading;

namespace MaisSabor.Wpf.Services.Toast;

public partial class ToastService : ObservableObject, IToastService
{
    private readonly DispatcherTimer _timer = new() { Interval = TimeSpan.FromSeconds(5) };

    [ObservableProperty]
    private string _message = string.Empty;

    [ObservableProperty]
    private bool _isVisible;

    public ToastService()
    {
        _timer.Tick += OnTimerTick;
    }

    public void Show(string message)
    {
        Message = message;
        IsVisible = true;

        _timer.Stop();
        _timer.Start();
    }

    private void OnTimerTick(object? sender, EventArgs e)
    {
        _timer.Stop();
        IsVisible = false;
    }
}