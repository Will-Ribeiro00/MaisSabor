using MaisSabor.Communication.Requests;

namespace MaisSabor.Application.UseCases.Products.Update;

public interface IUpdateProductUseCase
{
    Task Execute(int id, RequestProduct request);
}
