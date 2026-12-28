using MaisSabor.Domain.Entities;
using MaisSabor.Domain.Enums;
using MaisSabor.Domain.Repositories;
using Moq;

namespace CommonTestUtilities.Repositories;

public class ProductRepositoryBuilder
{
    private readonly Mock<IProductRepository> _repository;
    public Product? AddedProduct { get; private set; }

    public ProductRepositoryBuilder()
    {
        _repository = new Mock<IProductRepository>();

        _repository
            .Setup(repository => repository.Add(It.IsAny<Product>()))
            .Callback<Product>(product => AddedProduct = product);
    }

    public IProductRepository Build() => _repository.Object;

    public void GetAll(List<Product> products, bool isActive, ProductCategory? category)
    {
        _repository
            .Setup(repository => repository.GetAll(isActive, category))
            .ReturnsAsync(products);
    }

    public void GetByName(Product product)
    {
        _repository
            .Setup(repository => repository.GetByName(product.Name))
            .ReturnsAsync(product);
    }

    public void GetById(Product product)
    {
        _repository
            .Setup(repository => repository.GetById(product.Id))
            .ReturnsAsync(product);
    }
}
