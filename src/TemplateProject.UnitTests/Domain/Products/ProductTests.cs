using TemplateProject.Domain.Exceptions;
using TemplateProject.Domain.Products;

namespace TemplateProject.UnitTests.Domain.Products;

public class ProductTests
{
    [Fact]
    public void Create_WithValidData_SetsProperties()
    {
        var product = Product.Create("Widget", "A useful widget", 9.99m);

        Assert.NotEqual(Guid.Empty, product.Id);
        Assert.Equal("Widget", product.Name);
        Assert.Equal("A useful widget", product.Description);
        Assert.Equal(9.99m, product.Price);
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void Create_WithEmptyName_ThrowsDomainException(string name)
    {
        Assert.Throws<DomainException>(() => Product.Create(name, "description", 1m));
    }

    [Fact]
    public void Create_WithNegativePrice_ThrowsDomainException()
    {
        Assert.Throws<DomainException>(() => Product.Create("Widget", "description", -1m));
    }

    [Fact]
    public void UpdateDetails_WithValidData_UpdatesProperties()
    {
        var product = Product.Create("Widget", "description", 1m);

        product.UpdateDetails("New name", "New description", 2m);

        Assert.Equal("New name", product.Name);
        Assert.Equal("New description", product.Description);
        Assert.Equal(2m, product.Price);
    }

    [Fact]
    public void UpdateDetails_WithNegativePrice_ThrowsDomainExceptionAndLeavesStateUnchanged()
    {
        var product = Product.Create("Widget", "description", 1m);

        Assert.Throws<DomainException>(() => product.UpdateDetails("Widget", "description", -5m));
        Assert.Equal(1m, product.Price);
    }
}
