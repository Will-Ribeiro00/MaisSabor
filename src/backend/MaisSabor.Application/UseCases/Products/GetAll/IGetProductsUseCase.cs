using MaisSabor.Communication.Requests;
using MaisSabor.Communication.Responses;

namespace MaisSabor.Application.UseCases.Products.GetAll;

public interface IGetProductsUseCase
{
    Task<List<ResponseProduct>> Execute(RequestGetProducts request);
}
