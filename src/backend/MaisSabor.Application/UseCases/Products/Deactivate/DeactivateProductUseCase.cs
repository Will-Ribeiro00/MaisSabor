using MaisSabor.Domain.Repositories;
using MaisSabor.Exception;
using MaisSabor.Exception.ExceptionsBase;

namespace MaisSabor.Application.UseCases.Products.Deactivate;

public class DeactivateProductUseCase(IProductRepository productRepository, IUnitOfWork unitOfWork) : IDeactivateProductUseCase
{
    private readonly IProductRepository _productRepository = productRepository;
    private readonly IUnitOfWork _unitOfWork = unitOfWork;

    public async Task Execute(int id)
    {
        var product = await _productRepository.GetById(id) ?? throw new NotFoundException(ResourceMessageException.PRODUCT_NOT_FOUND);

        product.IsActive = false;

        await _unitOfWork.Commit();
    }
}
