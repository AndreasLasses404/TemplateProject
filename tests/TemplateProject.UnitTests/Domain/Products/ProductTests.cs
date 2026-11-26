using TemplateProject.Domain.Exceptions;
using TemplateProject.Domain.Products;

namespace TemplateProject.UnitTests.Domain.Products;

public class ProductTests
{
    private static readonly DateTimeOffset UtcNow = new(2026, 1, 1, 0, 0, 0, TimeSpan.Zero);

    [Fact]
    public void Create_WithValidData_SetsProperties()
    {
        var product = Product.Create("Widget", "A useful widget", 9.99m, UtcNow);

        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.Equal("Widget", product.Name);
        Assert.Equal("A useful widget", product.Description);
        Assert.Equal(9.99m, product.Price);
        Assert.Equal(UtcNow, product.CreatedAtUtc);
        Assert.Null(product.UpdatedAtUtc);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyName_ThrowsDomainException(string name)
    {
        Assert.Throws<DomainException>(() => Product.Create(name, "description", 1m, UtcNow));
    }

    [Fact]
    public void Create_WithNegativePrice_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() => Product.Create("Widget", "description", -1m, UtcNow));
    }

    [Fact]
    public void UpdateDetails_WithValidData_UpdatesPropertiesAndTimestamp()
    {
        var product = Product.Create("Widget", "description", 1m, UtcNow);
        var updatedAt = UtcNow.AddDays(1);

        product.UpdateDetails("New name", "New description", 2m, updatedAt);

        Assert.Equal("New name", product.Name);
        Assert.Equal("New description", product.Description);
        Assert.Equal(2m, product.Price);
        Assert.Equal(updatedAt, product.UpdatedAtUtc);
    }

    [Fact]
    public void UpdateDetails_WithNegativePrice_ThrowsDomainExceptionAndLeavesStateUnchanged()
    {
        var product = Product.Create("Widget", "description", 1m, UtcNow);

        Assert.Throws<DomainException>(() => product.UpdateDetails("Widget", "description", -5m, UtcNow));
        Assert.Equal(1m, product.Price);
    }
}
