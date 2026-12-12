using MaisSabor.Wpf.ViewModels;
using System.Windows;

namespace MaisSabor.Wpf;
public partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        InitializeComponent();
        DataContext = viewModel;
    }
}