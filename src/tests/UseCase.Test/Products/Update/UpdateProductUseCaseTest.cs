using CommonTestUtilities.Entities;
using CommonTestUtilities.Repositories;
using CommonTestUtilities.Requests;
using MaisSabor.Application.UseCases.Products.Update;
using MaisSabor.Domain.Enums;
using MaisSabor.Domain.Repositories;
using MaisSabor.Exception;
using MaisSabor.Exception.ExceptionsBase;
using Moq;
using Shouldly;

namespace UseCase.Test.Products.Update;

public class UpdateProductUseCaseTest
{
    private readonly ProductRepositoryBuilder _repository = new();
    private readonly IUnitOfWork _unitOfWork = UnitOfWorkBuilder.Build();

    [Fact]
    public async Task Success()
    {
        // Arrange
        var product = ProductBuilder.Build();
        var request = RequestProductBuilder.Build();
        _repository.GetById(product);

        // Act
        await CreateUseCase().Execute(product.Id, request);

        // Assert
        product.Name.ShouldBe(request.Name);
        product.Category.ShouldBe(request.Category);
        product.Price.ShouldBe(request.Price);
        VerifyCommit(Times.Once());
    }

    [Fact]
    public async Task SuccessKeepingSameName()
    {
        // Arrange
        var product = ProductBuilder.Build();
        var request = RequestProductBuilder.Build();
        request.Name = product.Name;
        _repository.GetById(product);
        _repository.GetByName(product);

        // Act
        await CreateUseCase().Execute(product.Id, request);

        // Assert
        product.Price.ShouldBe(request.Price);
        VerifyCommit(Times.Once());
    }

    [Theory]
    [InlineData(ProductCategory.Protein)]
    [InlineData(ProductCategory.SideDish)]
    public async Task SuccessPriceDiscarded(ProductCategory category)
    {
        // Arrange
        var product = ProductBuilder.Build();
        var request = RequestProductBuilder.Build(category);
        request.Price = 10;
        _repository.GetById(product);

        // Act
        await CreateUseCase().Execute(product.Id, request);

        // Assert
        product.Price.ShouldBeNull();
    }

    [Fact]
    public async Task ErrorValidation()
    {
        // Arrange
        var product = ProductBuilder.Build();
        var request = RequestProductBuilder.Build();
        request.Name = string.Empty;
        _repository.GetById(product);

        // Act
        Func<Task> act = async () => await CreateUseCase().Execute(product.Id, request);

        // Assert
        var exception = await act.ShouldThrowAsync<ErrorOnValidationException>();
        exception.GetErrorMessages().ShouldBe([ResourceMessageException.PRODUCT_NAME_EMPTY]);
        VerifyCommit(Times.Never());
    }

    [Fact]
    public async Task ErrorProductNotFound()
    {
        // Arrange
        var request = RequestProductBuilder.Build();

        // Act
        Func<Task> act = async () => await CreateUseCase().Execute(id: 999, request);

        // Assert
        var exception = await act.ShouldThrowAsync<NotFoundException>();
        exception.GetErrorMessages().ShouldBe([ResourceMessageException.PRODUCT_NOT_FOUND]);
        VerifyCommit(Times.Never());
    }

    [Fact]
    public async Task ErrorProductInactive()
    {
        // Arrange
        var product = ProductBuilder.Build();
        product.IsActive = false;
        var request = RequestProductBuilder.Build();
        _repository.GetById(product);

        // Act
        Func<Task> act = async () => await CreateUseCase().Execute(product.Id, request);

        // Assert
        var exception = await act.ShouldThrowAsync<ConflictException>();
        exception.GetErrorMessages().ShouldBe([ResourceMessageException.PRODUCT_INACTIVE_CANNOT_EDIT]);
        VerifyCommit(Times.Never());
    }

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task ErrorNameFromAnotherProduct(bool otherIsActive)
    {
        // Arrange
        var products = ProductBuilder.BuildList(2);
        var product = products[0];
        var otherProduct = products[1];
        product.Name = "Coca-Cola";
        otherProduct.Name = "Guaraná";
        otherProduct.IsActive = otherIsActive;

        var request = RequestProductBuilder.Build();
        request.Name = otherProduct.Name;
        _repository.GetById(product);
        _repository.GetByName(otherProduct);

        // Act
        Func<Task> act = async () => await CreateUseCase().Execute(product.Id, request);

        // Assert
        var expectedMessage = otherIsActive
            ? ResourceMessageException.PRODUCT_NAME_ALREADY_EXISTS
            : ResourceMessageException.PRODUCT_NAME_EXISTS_INACTIVE;

        var exception = await act.ShouldThrowAsync<ConflictException>();
        exception.GetErrorMessages().ShouldBe([expectedMessage]);
        product.Name.ShouldBe("Coca-Cola");
        VerifyCommit(Times.Never());
    }

    private UpdateProductUseCase CreateUseCase() => new(_repository.Build(), _unitOfWork);

    private void VerifyCommit(Times times) =>
        Mock.Get(_unitOfWork).Verify(unitOfWork => unitOfWork.Commit(), times);
}
