using Moq;
using TemplateProject.Application.Products;
using TemplateProject.Application.Products.DeleteProduct;
using TemplateProject.Domain.Products;

namespace TemplateProject.UnitTests.Application.Products;

public class DeleteProductServiceTests
{
    private readonly Mock<IProductRepository> _productRepository = new();
    private readonly DeleteProductService _service;

    public DeleteProductServiceTests()
    {
        _service = new DeleteProductService(_productRepository.Object);
    }

    [Fact]
    public async Task ExecuteAsync_WhenProductExists_RemovesItAndSucceeds()
    {
        var product = Product.Create("Widget", "description", 1m, DateTimeOffset.UtcNow);
        _productRepository
            .Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);

        var result = await _service.ExecuteAsync(product.Id, CancellationToken.None);

        Assert.True(result.IsSuccess);
        _productRepository.Verify(r => r.Remove(product), Times.Once);
        _productRepository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_WhenProductDoesNotExist_ReturnsNotFound()
    {
        var id = Guid.NewGuid();
        _productRepository
            .Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var result = await _service.ExecuteAsync(id, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("Product.NotFound", result.Error!.Code);
        _productRepository.Verify(r => r.Remove(It.IsAny<Product>()), Times.Never);
    }
}
