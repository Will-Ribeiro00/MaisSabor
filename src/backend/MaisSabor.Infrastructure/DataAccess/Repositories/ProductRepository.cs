using MaisSabor.Domain.Entities;
using MaisSabor.Domain.Enums;
using MaisSabor.Domain.Repositories;
using Microsoft.EntityFrameworkCore;

namespace MaisSabor.Infrastructure.DataAccess.Repositories;

internal class ProductRepository(MaisSaborDbContext dbContext) : IProductRepository
{
    private readonly MaisSaborDbContext _dbContext = dbContext;

    public async Task<List<Product>> GetAll(bool isActive, ProductCategory? category)
    {
        var query = _dbContext.Products
            .AsNoTracking()
            .Where(p => p.IsActive == isActive);

        if (category.HasValue)
            query = query.Where(p => p.Category == category.Value);

        return await query.OrderBy(p => p.Name).ToListAsync();
    }

    public async Task<Product?> GetByName(string name)
    {
        var product = await _dbContext.Products.AsNoTracking().ToListAsync();

        return product.FirstOrDefault(p =>
            string.Equals(p.Name.Trim(), name.Trim(), StringComparison.OrdinalIgnoreCase));
    }

    public async Task Add(Product product) => await _dbContext.Products.AddAsync(product);
}
