using Moq;
using TemplateProject.Application.Common;
using TemplateProject.Application.Products;
using TemplateProject.Application.Products.GetProducts;
using TemplateProject.Domain.Products;

namespace TemplateProject.UnitTests.Application.Products;

public class GetProductsQueryTests
{
    private readonly Mock<IProductRepository> _productRepository = new();
    private readonly GetProductsQuery _query;

    public GetProductsQueryTests()
    {
        _query = new GetProductsQuery(_productRepository.Object);
    }

    [Fact]
    public async Task ExecuteAsync_ReturnsPagedResponseFromRepository()
    {
        var products = new List<Product>
        {
            Product.Create("Widget", "d1", 1m, DateTimeOffset.UtcNow),
            Product.Create("Gadget", "d2", 2m, DateTimeOffset.UtcNow),
        };
        _productRepository
            .Setup(r => r.GetPagedAsync(0, 20, It.IsAny<CancellationToken>()))
            .ReturnsAsync((products, products.Count));

        var result = await _query.ExecuteAsync(new PagedRequest(1, 20), CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(2, result.Value.Items.Count);
        Assert.Equal(2, result.Value.TotalCount);
        Assert.Equal(1, result.Value.Page);
    }
}
