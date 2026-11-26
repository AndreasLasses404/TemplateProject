using TemplateProject.Application.Common;
using TemplateProject.Application.Products.GetProducts;
using TemplateProject.Contracts.Common;
using TemplateProject.Contracts.Products;

namespace TemplateProject.Api.Endpoints.Products;

public sealed class GetProductsEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/products", HandleAsync)
            .WithName("GetProducts")
            .WithTags("Products")
            .Produces<PagedResponse<ProductResponse>>(StatusCodes.Status200OK);
    }

    private static async Task<IResult> HandleAsync(
        IGetProductsQuery query,
        CancellationToken cancellationToken,
        int page = 1,
        int pageSize = 20)
    {
        var result = await query.ExecuteAsync(new PagedRequest(page, pageSize), cancellationToken);
        return Results.Ok(result.Value);
    }
}
