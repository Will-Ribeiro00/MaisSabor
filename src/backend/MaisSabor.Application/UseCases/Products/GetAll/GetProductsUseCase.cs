using MaisSabor.Communication.Requests;
using MaisSabor.Communication.Responses;
using MaisSabor.Domain.Repositories;

namespace MaisSabor.Application.UseCases.Products.GetAll;

public class GetProductsUseCase(IProductRepository productRepository) : IGetProductsUseCase
{
    private readonly IProductRepository _productRepository = productRepository;

    public async Task<List<ResponseProduct>> Execute(RequestGetProducts request)
    {
        var products = await _productRepository.GetAll(request.IsActive, request.Category);

        return [.. products.Select(p => new ResponseProduct
        {
            Id = p.Id,
            Name = p.Name,
            Category = p.Category,
            Price = p.Price,
        })];
    }
}
