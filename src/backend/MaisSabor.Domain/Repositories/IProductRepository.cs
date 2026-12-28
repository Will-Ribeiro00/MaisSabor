using MaisSabor.Domain.Entities;
using MaisSabor.Domain.Enums;

namespace MaisSabor.Domain.Repositories;

public interface IProductRepository
{
    Task<List<Product>> GetAll(bool isActive, ProductCategory? category);
    Task<Product?> GetByName(string name);
    Task<Product?> GetById(int id);
    Task Add(Product product);
}
