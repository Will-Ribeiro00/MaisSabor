using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MaisSabor.Application.UseCases.Products.Deactivate;
using MaisSabor.Application.UseCases.Products.GetAll;
using MaisSabor.Application.UseCases.Products.Reactivate;
using MaisSabor.Application.UseCases.Products.Register;
using MaisSabor.Application.UseCases.Products.Update;
using MaisSabor.Communication.Requests;
using MaisSabor.Communication.Responses;
using MaisSabor.Domain.Enums;
using MaisSabor.Domain.Extensions;
using MaisSabor.Exception.ExceptionsBase;
using MaisSabor.Wpf.Services.Dialog;
using MaisSabor.Wpf.Services.Toast;
using System.Collections.ObjectModel;

namespace MaisSabor.Wpf.ViewModels;

public partial class ProductsViewModel(
    IGetProductsUseCase getProductsUseCase,
    IRegisterProductUseCase registerProductUseCase,
    IUpdateProductUseCase updateProductUseCase,
    IDeactivateProductUseCase deactivateProductUseCase,
    IReactivateProductUseCase reactivateProductUseCase,
    IDialogService dialogService,
    IToastService toastService) : ScreenViewModel
{
    private readonly IGetProductsUseCase _getProductsUseCase = getProductsUseCase;
    private readonly IRegisterProductUseCase _registerProductUseCase = registerProductUseCase;
    private readonly IUpdateProductUseCase _updateProductUseCase = updateProductUseCase;
    private readonly IDeactivateProductUseCase _deactivateProductUseCase = deactivateProductUseCase;
    private readonly IReactivateProductUseCase _reactivateProductUseCase = reactivateProductUseCase;
    private readonly IDialogService _dialogService = dialogService;
    private readonly IToastService _toastService = toastService;

    public override string Title => "Produtos";
    public ObservableCollection<ResponseProduct> Products { get; } = [];

    public IReadOnlyList<ProductCategory> Categories { get; } = Enum.GetValues<ProductCategory>();
    public ObservableCollection<string> FormErrors { get; } = [];

    [ObservableProperty]
    [NotifyPropertyChangedFor(nameof(ShowInactive))]
    private bool _showActive = true;

    public bool ShowInactive => !ShowActive;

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

    private bool HasChanges => SelectedProduct is null
        ? !string.IsNullOrWhiteSpace(FormName) || FormPrice is not null
        : FormName.Trim() != SelectedProduct.Name
            || FormCategory != SelectedProduct.Category
            || FormPrice != SelectedProduct.Price;

    private bool CanSave => !IsEditing || HasChanges;

    public override void OnNavigatedTo() => LoadProductsCommand.Execute(null);

    public override Task<bool> CanLeave() => ConfirmDiscard();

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
        if (!await ConfirmDiscard())
        {
            OnPropertyChanged(nameof(SelectedCategory));
            return;
        }

        SelectedCategory = category;
        await LoadProducts();
    }

    [RelayCommand]
    private Task ShowActiveProducts() => ChangeStatus(showActive: true);

    [RelayCommand]
    private Task ShowInactiveProducts() => ChangeStatus(showActive: false);

    [RelayCommand]
    private async Task DeactivateProduct(ResponseProduct product)
    {
        if (!await ConfirmDiscard())
            return;

        var confirmed = await _dialogService.Confirm(
            $"Inativar \"{product.Name}\"?",
            "O produto deixará de aparecer no catálogo, mas poderá ser reativado a qualquer momento pelo filtro \"Inativos\".",
            "Inativar",
            "Cancelar");

        if (!confirmed)
            return;

        await _deactivateProductUseCase.Execute(product.Id);
        _toastService.Show($"Produto inativado com sucesso: \"{product.Name}\"");

        await LoadProducts();
    }

    [RelayCommand]
    private async Task ReactivateProduct(ResponseProduct product)
    {
        if (!await ConfirmDiscard())
            return;

        await _reactivateProductUseCase.Execute(product.Id);
        _toastService.Show($"Produto reativado com sucesso: \"{product.Name}\"");

        await LoadProducts();
    }

    [RelayCommand]
    private async Task NewProduct()
    {
        if (!await ConfirmDiscard())
            return;

        SelectedProduct = null;
        FillForm();
    }

    [RelayCommand]
    private async Task EditProduct(ResponseProduct product)
    {
        if (product == SelectedProduct)
            return;

        if (!await ConfirmDiscard())
        {
            OnPropertyChanged(nameof(SelectedProduct));
            return;
        }

        SelectedProduct = product;
    }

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

    private async Task<bool> ConfirmDiscard()
    {
        if (HasChanges is false)
            return true;

        var message = SelectedProduct is null
            ? "Você começou a cadastrar um produto e não salvou."
            : $"Você alterou \"{SelectedProduct.Name}\" e não salvou.";

        var discard = await _dialogService.Confirm(
            "Descartar as alterações?",
            message,
            "Descartar",
            "Continuar editando");

        if (discard)
            FillForm();

        return discard;
    }

    private void FillForm()
    {
        FormErrors.Clear();

        FormName = SelectedProduct?.Name ?? string.Empty;
        FormCategory = SelectedProduct?.Category ?? SelectedCategory ?? ProductCategory.Protein;
        FormPrice = SelectedProduct?.Price;
    }

    private async Task ChangeStatus(bool showActive)
    {
        if (!await ConfirmDiscard())
        {
            OnPropertyChanged(nameof(ShowActive));
            return;
        }

        ShowActive = showActive;
        await LoadProducts();
    }
}