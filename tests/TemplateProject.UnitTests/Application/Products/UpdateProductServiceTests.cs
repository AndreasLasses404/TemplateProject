using Moq;
using TemplateProject.Application.Products;
using TemplateProject.Application.Products.UpdateProduct;
using TemplateProject.Contracts.Products;
using TemplateProject.Domain.Products;

namespace TemplateProject.UnitTests.Application.Products;

public class UpdateProductServiceTests
{
    private readonly Mock<IProductRepository> _productRepository = new();
    private readonly UpdateProductService _service;

    public UpdateProductServiceTests()
    {
        _service = new UpdateProductService(_productRepository.Object, TimeProvider.System);
    }

    [Fact]
    public async Task ExecuteAsync_WhenProductDoesNotExist_ReturnsNotFound()
    {
        var id = Guid.NewGuid();
        _productRepository
            .Setup(r => r.GetByIdAsync(id, It.IsAny<CancellationToken>()))
            .ReturnsAsync((Product?)null);

        var command = new UpdateProductCommand(id, new UpdateProductRequest { Name = "New", Description = "D", Price = 1m });

        var result = await _service.ExecuteAsync(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("Product.NotFound", result.Error!.Code);
    }

    [Fact]
    public async Task ExecuteAsync_WhenNameTakenByAnotherProduct_ReturnsConflict()
    {
        var product = Product.Create("Widget", "description", 1m, DateTimeOffset.UtcNow);
        _productRepository
            .Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);
        _productRepository
            .Setup(r => r.ExistsWithNameAsync("Gadget", product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var command = new UpdateProductCommand(product.Id, new UpdateProductRequest { Name = "Gadget", Description = "D", Price = 2m });

        var result = await _service.ExecuteAsync(command, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("Product.NameAlreadyExists", result.Error!.Code);
    }

    [Fact]
    public async Task ExecuteAsync_WithValidData_UpdatesProductAndReturnsResponse()
    {
        var product = Product.Create("Widget", "description", 1m, DateTimeOffset.UtcNow);
        _productRepository
            .Setup(r => r.GetByIdAsync(product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(product);
        _productRepository
            .Setup(r => r.ExistsWithNameAsync("Widget v2", product.Id, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var command = new UpdateProductCommand(product.Id, new UpdateProductRequest { Name = "Widget v2", Description = "D2", Price = 5m });

        var result = await _service.ExecuteAsync(command, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("Widget v2", result.Value.Name);
        Assert.Equal(5m, result.Value.Price);
        _productRepository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }
}
