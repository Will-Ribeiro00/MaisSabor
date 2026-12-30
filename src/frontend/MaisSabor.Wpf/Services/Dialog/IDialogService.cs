using CommunityToolkit.Mvvm.Input;

namespace MaisSabor.Wpf.Services.Dialog;

public interface IDialogService
{
    bool IsOpen { get; }
    string Title { get; }
    string Message { get; }
    string AcceptText { get; }
    string CancelText { get; }

    IRelayCommand AcceptCommand { get; }
    IRelayCommand CancelCommand { get; }

    Task<bool> Confirm(string title, string message, string acceptText, string cancelText);
}
