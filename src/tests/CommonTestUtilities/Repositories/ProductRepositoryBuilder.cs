using MaisSabor.Domain.Entities;
using MaisSabor.Domain.Enums;
using MaisSabor.Domain.Repositories;
using Moq;

namespace CommonTestUtilities.Repositories;

public class ProductRepositoryBuilder
{
    private readonly Mock<IProductRepository> _repository;

    public ProductRepositoryBuilder() => _repository = new Mock<IProductRepository>();

    public IProductRepository Build() => _repository.Object;

    public void GetAll(List<Product> products, bool isActive, ProductCategory? category)
    {
        _repository
            .Setup(repository => repository.GetAll(isActive, category))
            .ReturnsAsync(products);
    }
}
