using MaisSabor.Application.UseCases.Products.GetAll;
using Microsoft.Extensions.DependencyInjection;

namespace MaisSabor.Application;

public static class DependencyInjectionExtension
{
    public static void AddApplication(this IServiceCollection services)
    {
        AddUseCases(services);
    }

    private static void AddUseCases(IServiceCollection services)
    {
        services.AddScoped<IGetProductsUseCase, GetProductsUseCase>();
    }
}
