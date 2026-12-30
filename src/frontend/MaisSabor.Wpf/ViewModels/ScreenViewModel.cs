using CommunityToolkit.Mvvm.ComponentModel;

namespace MaisSabor.Wpf.ViewModels;

public abstract class ScreenViewModel : ObservableObject
{
    public abstract string Title { get; }
    public virtual void OnNavigatedTo() { }
    public virtual Task<bool> CanLeave() => Task.FromResult(true);
}
