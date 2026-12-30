using MaisSabor.Communication.Responses;
using MaisSabor.Wpf.ViewModels;
using System.Windows.Controls;

namespace MaisSabor.Wpf.Views;
/// <summary>
/// Interaction logic for ProductsView.xaml
/// </summary>
public partial class ProductsView : UserControl
{
    public ProductsView()
    {
        InitializeComponent();
    }

    private void ProductsList_SelectionChanged(object sender, SelectionChangedEventArgs e)
    {
        if (ProductsList.SelectedItem is not ResponseProduct product)
            return;

        ProductsList.ScrollIntoView(product);

        if (DataContext is ProductsViewModel viewModel)
            viewModel.EditProductCommand.Execute(product);
    }
}
