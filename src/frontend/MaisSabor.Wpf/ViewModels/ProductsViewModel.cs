using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MaisSabor.Application.UseCases.Products.GetAll;
using MaisSabor.Application.UseCases.Products.Register;
using MaisSabor.Communication.Requests;
using MaisSabor.Communication.Responses;
using MaisSabor.Domain.Enums;
using MaisSabor.Domain.Extensions;
using MaisSabor.Exception.ExceptionsBase;
using MaisSabor.Wpf.Services.Toast;
using System.Collections.ObjectModel;

namespace MaisSabor.Wpf.ViewModels;

public partial class ProductsViewModel(
    IGetProductsUseCase getProductsUseCase,
    IRegisterProductUseCase registerProductUseCase,
    IToastService toastService) : ScreenViewModel
{
    private readonly IGetProductsUseCase _getProductsUseCase = getProductsUseCase;
    private readonly IRegisterProductUseCase _registerProductUseCase = registerProductUseCase;
    private readonly IToastService _toastService = toastService;

    public override string Title => "Produtos";
    public ObservableCollection<ResponseProduct> Products { get; } = [];

    public IReadOnlyList<ProductCategory> Categories { get; } = Enum.GetValues<ProductCategory>();
    public ObservableCollection<string> FormErrors { get; } = [];

    [ObservableProperty]
    private bool _showActive = true;

    [ObservableProperty]
    private ProductCategory? _selectedCategory;

    [ObservableProperty]
    private ResponseProduct? _selectedProduct;

    [ObservableProperty]
    private string _formName = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsPriceEnabled))]
    private ProductCategory _formCategory = ProductCategory.Protein;

    [ObservableProperty]
    private decimal? _formPrice;

    public bool IsPriceEnabled => FormCategory.HasOwnPrice();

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
    private async Task SelectCategory(ProductCategory? category)
    {
        SelectedCategory = category;
        await LoadProducts();
    }

    [RelayCommand]
    private async Task ShowActiveProducts()
    {
        ShowActive = true;
        await LoadProducts();
    }

    [RelayCommand]
    private async Task ShowInactiveProducts()
    {
        ShowActive = false;
        await LoadProducts();
    }

    [RelayCommand]
    private async Task RegisterProduct()
    {
        FormErrors.Clear();

        var request = new RequestRegisterProduct
        {
            Name = FormName,
            Category = FormCategory,
            Price = FormPrice
        };

        try
        {
            var response = await _registerProductUseCase.Execute(request);

            _toastService.Show($"Produto cadastrado com sucesso: \"{FormName.Trim()}\"");

            ClearForm();
            await ShowProduct(response.Id, request.Category);
        }
        catch (MaisSaborBaseException ex)
        {
            foreach (var message in ex.GetErrorMessages())
                FormErrors.Add(message);
        }
    }

    [RelayCommand]
    private void CancelForm()
    {
        FormErrors.Clear();
        ClearForm();
    }

    partial void OnFormCategoryChanged(ProductCategory value)
    {
        if (!value.HasOwnPrice())
            FormPrice = null;
    }

    private async Task ShowProduct(int productId, ProductCategory category)
    {
        ShowActive = true;
        SelectedCategory = category;

        await LoadProducts();

        SelectedProduct = Products.FirstOrDefault(product => product.Id == productId);
    }

    private void ClearForm()
    {
        FormName = string.Empty;
        FormPrice = null;
    }
}