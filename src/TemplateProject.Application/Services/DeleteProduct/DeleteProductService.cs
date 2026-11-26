using TemplateProject.Application.Common;
using TemplateProject.Application.Common.Errors;
using TemplateProject.Application.Repositories;

namespace TemplateProject.Application.Services.DeleteProduct;

public sealed class DeleteProductService : IDeleteProductService
{
    private readonly IProductRepository _productRepository;

    public DeleteProductService(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Result<Unit>> ExecuteAsync(Guid request, CancellationToken cancellationToken)
    {
        var product = await _productRepository.GetByIdAsync(request, cancellationToken);
        if (product is null)
        {
            return Result.Failure<Unit>(
                Error.NotFound("Product.NotFound", $"No product was found with id '{request}'."));
        }

        _productRepository.Remove(product);
        await _productRepository.SaveChangesAsync(cancellationToken);

        return Unit.Value;
    }
}
