using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MaisSabor.Application.UseCases.Products.GetAll;
using MaisSabor.Communication.Requests;
using MaisSabor.Communication.Responses;
using MaisSabor.Domain.Enums;
using System.Collections.ObjectModel;

namespace MaisSabor.Wpf.ViewModels;

public partial class ProductsViewModel(IGetProductsUseCase getProductsUseCase) : ScreenViewModel
{
    private readonly IGetProductsUseCase _getProductsUseCase = getProductsUseCase;
    public override string Title => "Produtos";
    public ObservableCollection<ResponseProduct> Products { get; } = [];

    [ObservableProperty]
    private bool _showActive = true;

    [ObservableProperty]
    private ProductCategory? _selectedCategory;

    public override void OnNavigatedTo() => LoadProductsCommand.Execute(null);

    [RelayCommand]
    private async Task LoadProducts()
    {
        var request = new RequestGetProducts
        {
            IsActive = ShowActive,
            Category = SelectedCategory
        };

        var products = await _getProductsUseCase.Execute(request);

        Products.Clear();

        foreach (var product in products)
            Products.Add(product);
    }

    [RelayCommand]
    private void ShowActiveProducts() => ShowActive = true;

    [RelayCommand]
    private void ShowInactiveProducts() => ShowActive = false;

    [RelayCommand]
    private void SelectCategory(ProductCategory? category) => SelectedCategory = category;

    partial void OnShowActiveChanged(bool value) => LoadProductsCommand.Execute(null);

    partial void OnSelectedCategoryChanged(ProductCategory? value) => LoadProductsCommand.Execute(null);
}
