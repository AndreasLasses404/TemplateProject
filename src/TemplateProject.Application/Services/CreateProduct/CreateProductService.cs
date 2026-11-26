using TemplateProject.Application.Common;
using TemplateProject.Application.Common.Errors;
using TemplateProject.Application.Repositories;
using TemplateProject.Contracts.Products;
using TemplateProject.Domain.Products;

namespace TemplateProject.Application.Services.CreateProduct;

public sealed class CreateProductService : ICreateProductService
{
    private readonly IProductRepository _productRepository;

    public CreateProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Result<ProductResponse>> ExecuteAsync(CreateProductRequest request, CancellationToken cancellationToken)
    {
        var nameTaken = await _productRepository.ExistsWithNameAsync(request.Name, excludingId: null, cancellationToken);
        if (nameTaken)
        {
            return Result.Failure<ProductResponse>(
                Error.Conflict("Product.NameAlreadyExists", $"A product named '{request.Name}' already exists."));
        }

        var product = Product.Create(request.Name, request.Description, request.Price);

        _productRepository.Add(product);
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
