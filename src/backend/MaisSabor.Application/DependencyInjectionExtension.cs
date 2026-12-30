using MaisSabor.Application.UseCases.Products.Deactivate;
using MaisSabor.Application.UseCases.Products.GetAll;
using MaisSabor.Application.UseCases.Products.Reactivate;
using MaisSabor.Application.UseCases.Products.Register;
using MaisSabor.Application.UseCases.Products.Update;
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
        services.AddScoped<IRegisterProductUseCase, RegisterProductUseCase>();
        services.AddScoped<IUpdateProductUseCase, UpdateProductUseCase>();
        services.AddScoped<IDeactivateProductUseCase, DeactivateProductUseCase>();
        services.AddScoped<IReactivateProductUseCase, ReactivateProductUseCase>();
    }
}
