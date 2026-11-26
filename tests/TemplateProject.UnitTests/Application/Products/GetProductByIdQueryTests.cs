using Moq;
using TemplateProject.Application.Products;
using TemplateProject.Application.Products.GetProductById;
using TemplateProject.Domain.Products;

namespace TemplateProject.UnitTests.Application.Products;

public class GetProductByIdQueryTests
{
    private readonly Mock<IProductRepository> _productRepository = new();
    private readonly GetProductByIdQuery _query;

    public GetProductByIdQueryTests()
    {
        _query = new GetProductByIdQuery(_productRepository.Object);
    }

    [Fact]
    public async Task ExecuteAsync_WhenProductExists_ReturnsMappedResponse()
    {
        var product = Product.Create("Widget", "description", 9.99m, DateTimeOffset.UtcNow);
        _productRepository
            .Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var result = await _query.ExecuteAsync(product.Id, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal(product.Id, result.Value.Id);
        Assert.Equal(product.Name, result.Value.Name);
    }

    [Fact]
    public async Task ExecuteAsync_WhenProductDoesNotExist_ReturnsNotFoundFailure()
    {
        var id = Guid.NewGuid();
        _productRepository
            .Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var result = await _query.ExecuteAsync(id, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("Product.NotFound", result.Error!.Code);
    }
}
