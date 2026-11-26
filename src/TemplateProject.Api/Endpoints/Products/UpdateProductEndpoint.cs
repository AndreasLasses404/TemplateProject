using TemplateProject.Api.Extensions;
using TemplateProject.Application.Products.UpdateProduct;
using TemplateProject.Contracts.Products;

namespace TemplateProject.Api.Endpoints.Products;

public sealed class UpdateProductEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPut("/api/products/{id:guid}", HandleAsync)
            .WithName("UpdateProduct")
            .WithTags("Products")
            .Produces<ProductResponse>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);
    }

    private static async Task<IResult> HandleAsync(
        Guid id,
        UpdateProductRequest request,
        IUpdateProductService service,
        CancellationToken cancellationToken)
    {
        var result = await service.ExecuteAsync(new UpdateProductCommand(id, request), cancellationToken);
        return result.IsSuccess ? Results.Ok(result.Value) : result.ToProblem();
    }
}
