using TemplateProject.Application.Common;
using TemplateProject.Application.Common.Errors;
using TemplateProject.Application.Repositories;
using TemplateProject.Contracts.Products;

namespace TemplateProject.Application.Services.UpdateProduct;

public sealed class UpdateProductService : IUpdateProductService
{
    private readonly IProductRepository _productRepository;

    public UpdateProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Result<ProductResponse>> ExecuteAsync(UpdateProductCommand request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request.Id, cancellationToken);
        if (product is null)
        {
            return Result.Failure<ProductResponse>(
                Error.NotFound("Product.NotFound", $"No product was found with id '{request.Id}'."));
        }

        var nameTaken = await _productRepository.ExistsWithNameAsync(request.Body.Name, excludingId: request.Id, cancellationToken);
        if (nameTaken)
        {
            return Result.Failure<ProductResponse>(
                Error.Conflict("Product.NameAlreadyExists", $"A product named '{request.Body.Name}' already exists."));
        }

        product.UpdateDetails(request.Body.Name, request.Body.Description, request.Body.Price);
        await _productRepository.SaveChangesAsync(cancellationToken);

        return new ProductResponse(
            product.Id,
            product.Name,
            product.Description,
            product.Price,
            product.CreatedAtUtc,
            product.UpdatedAtUtc);
    }
}
