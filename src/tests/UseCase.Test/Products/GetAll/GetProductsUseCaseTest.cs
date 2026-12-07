using CommonTestUtilities.Entities;
using CommonTestUtilities.Repositories;
using MaisSabor.Application.UseCases.Products.GetAll;
using MaisSabor.Communication.Requests;
using MaisSabor.Domain.Entities;
using MaisSabor.Domain.Enums;
using Shouldly;

namespace UseCase.Test.Products.GetAll;

public class GetProductsUseCaseTest
{
    [Fact]
    public async Task Success()
    {
        // Arrange
        var products = ProductBuilder.BuildList();
        var request = new RequestGetProducts();
        var useCase = CreateUseCase(products, request);

        // Act
        var result = await useCase.Execute(request);

        // Assert
        result.Count.ShouldBe(products.Count);

        for (var i = 0; i < products.Count; i++)
        {
            result[i].Id.ShouldBe(products[i].Id);
            result[i].Name.ShouldBe(products[i].Name);
            result[i].Category.ShouldBe(products[i].Category);
            result[i].Price.ShouldBe(products[i].Price);
        }
    }

    [Fact]
    public async Task SuccessWithFilters()
    {
        // Arrange
        var products = ProductBuilder.BuildList();
        var request = new RequestGetProducts
        {
            IsActive = false,
            Category = ProductCategory.Drink
        };
        var useCase = CreateUseCase(products, request);

        // Act
        var result = await useCase.Execute(request);

        // Assert
        result.Count.ShouldBe(products.Count);
    }

    [Fact]
    public async Task SuccessEmpty()
    {
        // Arrange
        var request = new RequestGetProducts();
        var useCase = CreateUseCase([], request);

        // Act
        var result = await useCase.Execute(request);

        // Assert
        result.ShouldNotBeNull();
        result.ShouldBeEmpty();
    }

    private static GetProductsUseCase CreateUseCase(List<Product> products, RequestGetProducts request)
    {
        var repository = new ProductRepositoryBuilder();
        repository.GetAll(products, request.IsActive, request.Category);

        return new GetProductsUseCase(repository.Build());
    }
}
