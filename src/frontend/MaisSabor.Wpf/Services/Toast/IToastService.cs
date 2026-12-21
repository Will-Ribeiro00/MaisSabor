namespace MaisSabor.Wpf.Services.Toast;

public interface IToastService
{
    string Message { get; }
    bool IsVisible { get; }
    void Show(string message);
}
