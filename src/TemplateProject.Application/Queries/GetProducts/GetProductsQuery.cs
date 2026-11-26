using TemplateProject.Application.Common;
using TemplateProject.Application.Repositories;
using TemplateProject.Contracts.Common;
using TemplateProject.Contracts.Products;

namespace TemplateProject.Application.Queries.GetProducts;

public sealed class GetProductsQuery : IGetProductsQuery
{
    private readonly IProductRepository _productRepository;

    public GetProductsQuery(IProductRepository productRepository)
    {
        _productRepository = productRepository;
    }

    public async Task<Result<PagedResponse<ProductResponse>>> ExecuteAsync(PagedRequest request, CancellationToken cancellationToken)
    {
        var (items, totalCount) = await _productRepository.GetPagedAsync(
            request.SkipCount,
            request.NormalizedPageSize,
            cancellationToken);

        var responses = items
            .Select(p => new ProductResponse(p.Id, p.Name, p.Description, p.Price, p.CreatedAtUtc, p.UpdatedAtUtc))
            .ToList();

        return new PagedResponse<ProductResponse>(responses, request.NormalizedPage, request.NormalizedPageSize, totalCount);
    }
}
