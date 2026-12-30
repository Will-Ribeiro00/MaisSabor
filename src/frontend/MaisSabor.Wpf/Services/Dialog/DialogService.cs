using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace MaisSabor.Wpf.Services.Dialog;

public partial class DialogService : ObservableObject, IDialogService
{
    private TaskCompletionSource<bool>? _answer;

    [ObservableProperty]
    private bool _isOpen;

    [ObservableProperty]
    private string _title = string.Empty;

    [ObservableProperty]
    private string _message = string.Empty;

    [ObservableProperty]
    private string _acceptText = string.Empty;

    [ObservableProperty]
    private string _cancelText = string.Empty;

    public Task<bool> Confirm(string title, string message, string acceptText, string cancelText)
    {
        Title = title;
        Message = message;
        AcceptText = acceptText;
        CancelText = cancelText;

        _answer = new TaskCompletionSource<bool>();
        IsOpen = true;

        return _answer.Task;
    }

    [RelayCommand]
    private void Accept() => Close(true);

    [RelayCommand]
    private void Cancel() => Close(false);

    private void Close(bool answer)
    {
        IsOpen = false;
        _answer?.TrySetResult(answer);
    }
}
