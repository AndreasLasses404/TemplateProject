using TemplateProject.Api.Extensions;
using TemplateProject.Application.Products.CreateProduct;
using TemplateProject.Contracts.Products;

namespace TemplateProject.Api.Endpoints.Products;

public sealed class CreateProductEndpoint : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        app.MapPost("/api/products", HandleAsync)
            .WithName("CreateProduct")
            .WithTags("Products")
            .Produces<ProductResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status409Conflict);
    }

    private static async Task<IResult> HandleAsync(
        CreateProductRequest request,
        ICreateProductService service,
        CancellationToken cancellationToken)
    {
        var result = await service.ExecuteAsync(request, cancellationToken);

        return result.IsSuccess
            ? Results.CreatedAtRoute("GetProductById", new { id = result.Value.Id }, result.Value)
            : result.ToProblem();
    }
}
