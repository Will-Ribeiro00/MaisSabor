using MaisSabor.Domain.Enums;

namespace MaisSabor.Domain.Extensions;

public static class ProductCategoryExtensions
{
    public static bool HasOwnPrice(this ProductCategory category) =>
        category is ProductCategory.Drink or ProductCategory.Dessert;
}
