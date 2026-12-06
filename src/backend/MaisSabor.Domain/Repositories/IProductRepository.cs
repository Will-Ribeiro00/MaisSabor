using MaisSabor.Domain.Entities;
using MaisSabor.Domain.Enums;

namespace MaisSabor.Domain.Repositories;

public interface IProductRepository
{
    Task<List<Product>> GetAll(bool isActive, ProductCategory? category);
}
