using CommonTestUtilities.Entities;
using CommonTestUtilities.Repositories;
using MaisSabor.Application.UseCases.Products.Reactivate;
using MaisSabor.Domain.Repositories;
using MaisSabor.Exception;
using MaisSabor.Exception.ExceptionsBase;
using Moq;
using Shouldly;

namespace UseCase.Test.Products.Reactivate;

public class ReactivateProductUseCaseTest
{
    private readonly ProductRepositoryBuilder _repository = new();
    private readonly IUnitOfWork _unitOfWork = UnitOfWorkBuilder.Build();

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public async Task Success(bool isActive)
    {
        // Arrange
        var product = ProductBuilder.Build();
        product.IsActive = isActive;
        _repository.GetById(product);

        // Act
        await CreateUseCase().Execute(product.Id);

        // Assert
        product.IsActive.ShouldBeTrue();
        VerifyCommit(Times.Once());
    }

    [Fact]
    public async Task ErrorProductNotFound()
    {
        // Act
        Func<Task> act = async () => await CreateUseCase().Execute(id: 999);

        // Assert
        var exception = await act.ShouldThrowAsync<NotFoundException>();
        exception.GetErrorMessages().ShouldBe([ResourceMessageException.PRODUCT_NOT_FOUND]);
        VerifyCommit(Times.Never());
    }

    private ReactivateProductUseCase CreateUseCase() => new(_repository.Build(), _unitOfWork);

    private void VerifyCommit(Times times) => Mock.Get(_unitOfWork).Verify(unitOfWork => unitOfWork.Commit(), times);
}
