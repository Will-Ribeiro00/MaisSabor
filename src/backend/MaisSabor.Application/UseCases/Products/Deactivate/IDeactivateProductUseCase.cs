namespace MaisSabor.Application.UseCases.Products.Deactivate;

public interface IDeactivateProductUseCase
{
    Task Execute(int id);
}
