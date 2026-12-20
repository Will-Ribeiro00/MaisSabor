using Bogus;
using MaisSabor.Communication.Requests;
using MaisSabor.Domain.Enums;
using MaisSabor.Domain.Extensions;

namespace CommonTestUtilities.Requests;

public class RequestRegisterProductBuilder
{
    public static RequestRegisterProduct Build(ProductCategory category = ProductCategory.Drink)
    {
        return new Faker<RequestRegisterProduct>()
            .RuleFor(r => r.Name, f => f.Commerce.ProductName())
            .RuleFor(r => r.Category, _ => category)
            .RuleFor(r => r.Price, f => category.HasOwnPrice()
                ? Math.Round(f.Random.Decimal(1, 50), 2)
                : null);
    }
}
