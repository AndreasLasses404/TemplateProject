using TemplateProject.Api.Extensions;
using TemplateProject.Application.Products.DeleteProduct;

namespace TemplateProject.Api.Endpoints.Products;

public sealed class DeleteProductEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapDelete("/api/products/{id:guid}", HandleAsync)
            .WithName("DeleteProduct")
            .WithTags("Products")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> HandleAsync(
        Guid id,
        IDeleteProductService service,
        CancellationToken cancellationToken)
    {
        var result = await service.ExecuteAsync(id, cancellationToken);
        return result.IsSuccess ? Results.NoContent() : result.ToProblem();
    }
}
