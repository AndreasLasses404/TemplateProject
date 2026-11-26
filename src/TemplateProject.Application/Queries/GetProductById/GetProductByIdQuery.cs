using TemplateProject.Application.Common;
using TemplateProject.Application.Common.Errors;
using TemplateProject.Application.Repositories;
using TemplateProject.Contracts.Products;

namespace TemplateProject.Application.Queries.GetProductById;

public sealed class GetProductByIdQuery : IGetProductByIdQuery
{
    private readonly IProductRepository _productRepository;

    public GetProductByIdQuery(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Result<ProductResponse>> ExecuteAsync(Guid request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request, cancellationToken);

        if (product is null)
        {
            return Result.Failure<ProductResponse>(
                Error.NotFound("Product.NotFound", $"No product was found with id '{request}'."));
        }

        return new ProductResponse(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            product.CreatedAtUtc,
            product.UpdatedAtUtc);
    }
}
