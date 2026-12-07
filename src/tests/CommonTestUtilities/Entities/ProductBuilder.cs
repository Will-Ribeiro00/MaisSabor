using Bogus;
using MaisSabor.Domain.Entities;
using MaisSabor.Domain.Enums;

namespace CommonTestUtilities.Entities;

public class ProductBuilder
{
    public static Product Build() => CreateFaker().Generate();

    public static List<Product> BuildList(int count = 3) => CreateFaker().Generate(count);

    private static Faker<Product> CreateFaker()
    {
        return new Faker<Product>()
            .RuleFor(p => p.Id, f => f.IndexFaker + 1)
            .RuleFor(p => p.Name, f => f.Commerce.ProductName())
            .RuleFor(p => p.Category, f => f.PickRandom<ProductCategory>())
            .RuleFor(p => p.Price, (f, p) => HasOwnPrice(p.Category)
                ? Math.Round(f.Random.Decimal(1, 50), 2) 
                : null)
            .RuleFor(p => p.IsActive, _ => true)
            .RuleFor(p => p.CreatedAt, f => f.Date.Recent());
    }
    
    private static bool HasOwnPrice(ProductCategory category) => category is ProductCategory.Drink or ProductCategory.Dessert;
}
