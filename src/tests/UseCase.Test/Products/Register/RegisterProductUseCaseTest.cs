using CommonTestUtilities.Entities;
using CommonTestUtilities.Repositories;
using CommonTestUtilities.Requests;
using MaisSabor.Application.UseCases.Products.Register;
using MaisSabor.Domain.Entities;
using MaisSabor.Domain.Enums;
using MaisSabor.Exception;
using MaisSabor.Exception.ExceptionsBase;
using Shouldly;

namespace UseCase.Test.Products.Register;

public class RegisterProductUseCaseTest
{
    [Fact]
    public async Task Success()
    {
        // Arrange
        var request = RequestRegisterProductBuilder.Build();
        var repository = new ProductRepositoryBuilder();
        var useCase = CreateUseCase(repository);

        // Act
        await useCase.Execute(request);

        // Assert
        var product = repository.AddedProduct;
        product.ShouldNotBeNull();
        product.Name.ShouldBe(request.Name);
        product.Category.ShouldBe(request.Category);
        product.Price.ShouldBe(request.Price);
        product.IsActive.ShouldBeTrue();
    }

    [Fact]
    public async Task SuccessNameTrimmed()
    {
        // Arrange
        var request = RequestRegisterProductBuilder.Build();
        var expectedName = request.Name;
        request.Name = $"   {request.Name}   ";

        var repository = new ProductRepositoryBuilder();
        var useCase = CreateUseCase(repository);

        // Act
        await useCase.Execute(request);

        // Assert
        repository.AddedProduct.ShouldNotBeNull();
        repository.AddedProduct.Name.ShouldBe(expectedName);
    }

    [Fact]
    public async Task SuccessPriceDiscardedForProtein()
    {
        // Arrange
        var request = RequestRegisterProductBuilder.Build(ProductCategory.Protein);
        request.Price = 10;

        var repository = new ProductRepositoryBuilder();
        var useCase = CreateUseCase(repository);

        // Act
        await useCase.Execute(request);

        // Assert
        repository.AddedProduct.ShouldNotBeNull();
        repository.AddedProduct.Price.ShouldBeNull();
    }

    [Fact]
    public async Task SuccessPriceDiscardedForSideDish()
    {
        // Arrange
        var request = RequestRegisterProductBuilder.Build(ProductCategory.SideDish);
        request.Price = 10;

        var repository = new ProductRepositoryBuilder();
        var useCase = CreateUseCase(repository);

        // Act
        await useCase.Execute(request);

        // Assert
        repository.AddedProduct.ShouldNotBeNull();
        repository.AddedProduct.Price.ShouldBeNull();
    }

    [Fact]
    public async Task ErrorValidation()
    {
        // Arrange
        var request = RequestRegisterProductBuilder.Build();
        request.Name = string.Empty;

        var repository = new ProductRepositoryBuilder();
        var useCase = CreateUseCase(repository);

        // Act
        Func<Task> act = async () => await useCase.Execute(request);

        // Assert
        var exception = await act.ShouldThrowAsync<ErrorOnValidationException>();
        exception.GetErrorMessages().ShouldHaveSingleItem();
        exception.GetErrorMessages().ShouldContain(ResourceMessageException.PRODUCT_NAME_EMPTY);
        repository.AddedProduct.ShouldBeNull();
    }

    [Fact]
    public async Task ErrorNameAlreadyExists()
    {
        // Arrange
        var existingProduct = ProductBuilder.Build();

        var request = RequestRegisterProductBuilder.Build();
        request.Name = existingProduct.Name;

        var repository = new ProductRepositoryBuilder();
        var useCase = CreateUseCase(repository, existingProduct);

        // Act
        Func<Task> act = async () => await useCase.Execute(request);

        // Assert
        var exception = await act.ShouldThrowAsync<ConflictException>();
        exception.GetErrorMessages().ShouldHaveSingleItem();
        exception.GetErrorMessages().ShouldContain(ResourceMessageException.PRODUCT_NAME_ALREADY_EXISTS);
        repository.AddedProduct.ShouldBeNull();
    }

    [Fact]
    public async Task ErrorNameExistsInactive()
    {
        // Arrange
        var existingProduct = ProductBuilder.Build();
        existingProduct.IsActive = false;

        var request = RequestRegisterProductBuilder.Build();
        request.Name = existingProduct.Name;

        var repository = new ProductRepositoryBuilder();
        var useCase = CreateUseCase(repository, existingProduct);

        // Act
        Func<Task> act = async () => await useCase.Execute(request);

        // Assert
        var exception = await act.ShouldThrowAsync<ConflictException>();
        exception.GetErrorMessages().ShouldHaveSingleItem();
        exception.GetErrorMessages().ShouldContain(ResourceMessageException.PRODUCT_NAME_EXISTS_INACTIVE);
        repository.AddedProduct.ShouldBeNull();
    }

    private static RegisterProductUseCase CreateUseCase(ProductRepositoryBuilder repository, Product? existingProduct = null)
    {
        if (existingProduct is not null)
            repository.GetByName(existingProduct);

        return new RegisterProductUseCase(repository.Build(), UnitOfWorkBuilder.Build());
    }
}
