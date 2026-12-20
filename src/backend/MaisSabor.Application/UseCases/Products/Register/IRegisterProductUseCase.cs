using MaisSabor.Communication.Requests;
using MaisSabor.Communication.Responses;

namespace MaisSabor.Application.UseCases.Products.Register;

public interface IRegisterProductUseCase
{
    Task<ResponseRegisteredProduct> Execute(RequestRegisterProduct request);
}
