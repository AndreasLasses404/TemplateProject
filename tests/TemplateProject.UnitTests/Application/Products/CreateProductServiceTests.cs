using Moq;
using TemplateProject.Application.Products;
using TemplateProject.Application.Products.CreateProduct;
using TemplateProject.Contracts.Products;
using TemplateProject.Domain.Products;

namespace TemplateProject.UnitTests.Application.Products;

public class CreateProductServiceTests
{
    private readonly Mock<IProductRepository> _productRepository = new();
    private readonly CreateProductService _service;

    public CreateProductServiceTests()
    {
        _service = new CreateProductService(_productRepository.Object, TimeProvider.System);
    }

    [Fact]
    public async Task ExecuteAsync_WithUniqueName_AddsProductAndReturnsResponse()
    {
        _productRepository
            .Setup(r => r.ExistsWithNameAsync("Widget", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(false);

        var request = new CreateProductRequest { Name = "Widget", Description = "A widget", Price = 9.99m };

        var result = await _service.ExecuteAsync(request, CancellationToken.None);

        Assert.True(result.IsSuccess);
        Assert.Equal("Widget", result.Value.Name);
        _productRepository.Verify(r => r.Add(It.Is<Product>(p => p.Name == "Widget")), Times.Once);
        _productRepository.Verify(r => r.SaveChangesAsync(It.IsAny<CancellationToken>()), Times.Once);
    }

    [Fact]
    public async Task ExecuteAsync_WithDuplicateName_ReturnsConflictAndDoesNotAdd()
    {
        _productRepository
            .Setup(r => r.ExistsWithNameAsync("Widget", null, It.IsAny<CancellationToken>()))
            .ReturnsAsync(true);

        var request = new CreateProductRequest { Name = "Widget", Description = "A widget", Price = 9.99m };

        var result = await _service.ExecuteAsync(request, CancellationToken.None);

        Assert.True(result.IsFailure);
        Assert.Equal("Product.NameAlreadyExists", result.Error!.Code);
        _productRepository.Verify(r => r.Add(It.IsAny<Product>()), Times.Never);
    }
}
