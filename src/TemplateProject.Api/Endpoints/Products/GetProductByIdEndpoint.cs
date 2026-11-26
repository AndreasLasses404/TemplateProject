using TemplateProject.Api.Extensions;
using TemplateProject.Application.Products.GetProductById;
using TemplateProject.Contracts.Products;

namespace TemplateProject.Api.Endpoints.Products;

public sealed class GetProductByIdEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapGet("/api/products/{id:guid}", HandleAsync)
            .WithName("GetProductById")
            .WithTags("Products")
            .Produces<ProductResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> HandleAsync(
        Guid id,
        IGetProductByIdQuery query,
        CancellationToken cancellationToken)
    {
        var result = await query.ExecuteAsync(id, cancellationToken);
        return result.IsSuccess ? Results.Ok(result.Value) : result.ToProblem();
    }
}
