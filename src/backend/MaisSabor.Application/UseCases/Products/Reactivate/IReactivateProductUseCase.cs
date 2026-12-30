namespace MaisSabor.Application.UseCases.Products.Reactivate;

public interface IReactivateProductUseCase
{
    Task Execute(int id);
}
