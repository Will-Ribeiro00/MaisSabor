using MaisSabor.Communication.Requests;
using MaisSabor.Communication.Responses;
using MaisSabor.Domain.Entities;
using MaisSabor.Domain.Extensions;
using MaisSabor.Domain.Repositories;
using MaisSabor.Exception;
using MaisSabor.Exception.ExceptionsBase;

namespace MaisSabor.Application.UseCases.Products.Register;

public class RegisterProductUseCase(IProductRepository productRepository, IUnitOfWork unitOfWork) : IRegisterProductUseCase
{
    private readonly IProductRepository _productRepository = productRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task<ResponseRegisteredProduct> Execute(RequestRegisterProduct request)
    {
        Validate(request);

        var name = request.Name.Trim();

        var existingProduct = await _productRepository.GetByName(name);
        if (existingProduct is not null)
        {
            var message = existingProduct.IsActive
                ? ResourceMessageException.PRODUCT_NAME_ALREADY_EXISTS
                : ResourceMessageException.PRODUCT_NAME_EXISTS_INACTIVE;

            throw new ConflictException(message);
        }

        var product = new Product
        {
            Name = name,
            Category = request.Category,
            Price = request.Category.HasOwnPrice() ? request.Price : null
        };

        await _productRepository.Add(product);
        await _unitOfWork.Commit();

        return new ResponseRegisteredProduct
        {
            Id = product.Id
        };
    }

    private static void Validate(RequestRegisterProduct request)
    {
        var result = new RegisterProductValidator().Validate(request);

        if (result.IsValid is false)
            throw new ErrorOnValidationException([.. result.Errors.Select(e => e.ErrorMessage)]);
    }
}
