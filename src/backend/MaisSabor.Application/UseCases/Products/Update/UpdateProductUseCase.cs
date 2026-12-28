using MaisSabor.Communication.Requests;
using MaisSabor.Domain.Extensions;
using MaisSabor.Domain.Repositories;
using MaisSabor.Exception;
using MaisSabor.Exception.ExceptionsBase;

namespace MaisSabor.Application.UseCases.Products.Update;

public class UpdateProductUseCase(IProductRepository productRepository, IUnitOfWork unitOfWork) : IUpdateProductUseCase
{
    private readonly IProductRepository _productRepository = productRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task Execute(int id, RequestProduct request)
    {
        Validate(request);

        var product = await _productRepository.GetById(id)
            ?? throw new NotFoundException(ResourceMessageException.PRODUCT_NOT_FOUND);

        if (product.IsActive is false)
            throw new ConflictException(ResourceMessageException.PRODUCT_INACTIVE_CANNOT_EDIT);

        var name = request.Name.Trim();

        await EnsureNameIsAvailable(id, name);

        product.Name = name;
        product.Category = request.Category;
        product.Price = request.Category.HasOwnPrice() ? request.Price : null;

        await _unitOfWork.Commit();
    }

    private async Task EnsureNameIsAvailable(int id, string name)
    {
        var existingProduct = await _productRepository.GetByName(name);

        if (existingProduct is null || existingProduct.Id == id)
            return;

        var message = existingProduct.IsActive
            ? ResourceMessageException.PRODUCT_NAME_ALREADY_EXISTS
            : ResourceMessageException.PRODUCT_NAME_EXISTS_INACTIVE;

        throw new ConflictException(message);
    }

    private static void Validate(RequestProduct request)
    {
        var result = new ProductValidator().Validate(request);

        if (result.IsValid is false)
            throw new ErrorOnValidationException([.. result.Errors.Select(e => e.ErrorMessage)]);
    }
}
