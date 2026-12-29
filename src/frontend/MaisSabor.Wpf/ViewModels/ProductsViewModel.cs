using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MaisSabor.Application.UseCases.Products.GetAll;
using MaisSabor.Application.UseCases.Products.Register;
using MaisSabor.Application.UseCases.Products.Update;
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
    IUpdateProductUseCase updateProductUseCase,
    IToastService toastService) : ScreenViewModel
{
    private readonly IGetProductsUseCase _getProductsUseCase = getProductsUseCase;
    private readonly IRegisterProductUseCase _registerProductUseCase = registerProductUseCase;
    private readonly IUpdateProductUseCase _updateProductUseCase = updateProductUseCase;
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
    [NotifyPropertyChangedFor(nameof(IsEditing))]
    [NotifyCanExecuteChangedFor(nameof(SaveProductCommand))]
    private ResponseProduct? _selectedProduct;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveProductCommand))]
    private string _formName = string.Empty;

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(IsPriceEnabled))]
    [NotifyCanExecuteChangedFor(nameof(SaveProductCommand))]
    private ProductCategory _formCategory = ProductCategory.Protein;

    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SaveProductCommand))]
    private decimal? _formPrice;

    public bool IsPriceEnabled => FormCategory.HasOwnPrice();
    public bool IsEditing => SelectedProduct is not null;

    private bool HasChanges => SelectedProduct is not null
        && (FormName.Trim() != SelectedProduct.Name
            || FormCategory != SelectedProduct.Category
            || FormPrice != SelectedProduct.Price);

    private bool CanSave => !IsEditing || HasChanges;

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

        SelectedProduct = ShowActive ? Products.FirstOrDefault() : null;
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
    private void NewProduct()
    {
        SelectedProduct = null;
        FillForm();
    }

    [RelayCommand]
    private void EditProduct(ResponseProduct product) => SelectedProduct = product;

    [RelayCommand]
    private void CancelForm() => FillForm();

    [RelayCommand(CanExecute = nameof(CanSave))]
    private async Task SaveProduct()
    {
        FormErrors.Clear();

        var request = new RequestProduct
        {
            Name = FormName,
            Category = FormCategory,
            Price = FormPrice
        };

        try
        {
            var productId = await RegisterOrUpdate(request);

            await ShowProduct(productId, request.Category);
        }
        catch (MaisSaborBaseException ex)
        {
            foreach (var message in ex.GetErrorMessages())
            {
                FormErrors.Add(message);
            }
        }
    }

    partial void OnSelectedProductChanged(ResponseProduct? value) => FillForm();

    partial void OnFormCategoryChanged(ProductCategory value)
    {
        if (value.HasOwnPrice() is false)
            FormPrice = null;
    }

    private async Task<int> RegisterOrUpdate(RequestProduct request)
    {
        if (SelectedProduct is null)
        {
            var response = await _registerProductUseCase.Execute(request);
            _toastService.Show($"Produto cadastrado com sucesso: \"{request.Name.Trim()}\"");

            return response.Id;
        }

        var productId = SelectedProduct.Id;

        await _updateProductUseCase.Execute(productId, request);
        _toastService.Show($"Produto alterado com sucesso: \"{request.Name.Trim()}\"");

        return productId;
    }

    private async Task ShowProduct(int productId, ProductCategory category)
    {
        ShowActive = true;

        if(SelectedCategory is not null)
            SelectedCategory = category;

        await LoadProducts();

        SelectedProduct = Products.FirstOrDefault(product => product.Id == productId);
    }

    private void FillForm()
    {
        FormErrors.Clear();

        FormName = SelectedProduct?.Name ?? string.Empty;
        FormCategory = SelectedProduct?.Category ?? SelectedCategory ?? ProductCategory.Protein;
        FormPrice = SelectedProduct?.Price;
    }
}