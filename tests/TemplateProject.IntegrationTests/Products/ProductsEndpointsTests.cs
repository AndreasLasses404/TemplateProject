using System.Net;
using System.Net.Http.Json;
using TemplateProject.Contracts.Products;

namespace TemplateProject.IntegrationTests.Products;

public class ProductsEndpointsTests : IClassFixture<IntegrationTestWebAppFactory>
{
    private readonly HttpClient _client;

    public ProductsEndpointsTests(IntegrationTestWebAppFactory factory)
    {
        _client = factory.CreateClient();
    }

    [Fact]
    public async Task CreateProduct_WithValidRequest_ReturnsCreatedWithLocation()
    {
        var request = new CreateProductRequest { Name = UniqueName(), Description = "A widget", Price = 9.99m };

        var response = await _client.PostAsJsonAsync("/api/products", request);

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        Assert.NotNull(response.Headers.Location);

        var body = await response.Content.ReadFromJsonAsync<ProductResponse>();
        Assert.NotNull(body);
        Assert.Equal(request.Name, body!.Name);
        Assert.NotEqual(default, body.CreatedAtUtc);
        Assert.Null(body.UpdatedAtUtc);
    }

    [Fact]
    public async Task CreateProduct_WithDuplicateName_ReturnsConflict()
    {
        var request = new CreateProductRequest { Name = UniqueName(), Description = "A widget", Price = 9.99m };

        var first = await _client.PostAsJsonAsync("/api/products", request);
        Assert.Equal(HttpStatusCode.Created, first.StatusCode);

        var second = await _client.PostAsJsonAsync("/api/products", request);
        Assert.Equal(HttpStatusCode.Conflict, second.StatusCode);
    }

    [Fact]
    public async Task CreateProduct_WithMissingName_ReturnsValidationProblem()
    {
        var request = new CreateProductRequest { Name = string.Empty, Description = "A widget", Price = 9.99m };

        var response = await _client.PostAsJsonAsync("/api/products", request);

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
    }

    [Fact]
    public async Task GetProductById_WhenProductExists_ReturnsProduct()
    {
        var created = await CreateProductAsync();

        var response = await _client.GetAsync($"/api/products/{created.Id}");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ProductResponse>();
        Assert.Equal(created.Id, body!.Id);
    }

    [Fact]
    public async Task GetProductById_WhenProductDoesNotExist_ReturnsNotFound()
    {
        var response = await _client.GetAsync($"/api/products/{Guid.NewGuid()}");

        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task UpdateProduct_WithValidData_ReturnsUpdatedProduct()
    {
        var created = await CreateProductAsync();
        var update = new UpdateProductRequest { Name = UniqueName(), Description = "Updated", Price = 19.99m };

        var response = await _client.PutAsJsonAsync($"/api/products/{created.Id}", update);

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<ProductResponse>();
        Assert.Equal(update.Name, body!.Name);
        Assert.Equal(19.99m, body.Price);
        Assert.NotNull(body.UpdatedAtUtc);
        Assert.True(body.UpdatedAtUtc >= body.CreatedAtUtc);
    }

    [Fact]
    public async Task DeleteProduct_WhenProductExists_RemovesIt()
    {
        var created = await CreateProductAsync();

        var deleteResponse = await _client.DeleteAsync($"/api/products/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, deleteResponse.StatusCode);

        var getResponse = await _client.GetAsync($"/api/products/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    [Fact]
    public async Task GetProducts_ReturnsPagedResults()
    {
        await CreateProductAsync();
        await CreateProductAsync();

        var response = await _client.GetAsync("/api/products?page=1&pageSize=1");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var body = await response.Content.ReadFromJsonAsync<PagedResponseDto>();
        Assert.NotNull(body);
        Assert.Single(body!.Items);
        Assert.True(body.TotalCount >= 2);
    }

    private async Task<ProductResponse> CreateProductAsync()
    {
        var request = new CreateProductRequest { Name = UniqueName(), Description = "A widget", Price = 9.99m };
        var response = await _client.PostAsJsonAsync("/api/products", request);
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<ProductResponse>())!;
    }

    private static string UniqueName() => $"Widget-{Guid.NewGuid():N}";

    private sealed record PagedResponseDto(List<ProductResponse> Items, int Page, int PageSize, int TotalCount);
}
