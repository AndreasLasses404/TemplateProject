using TemplateProject.Api.Extensions;
using TemplateProject.Application.Common;
using TemplateProject.Application.Products.CreateProduct;
using TemplateProject.Application.Products.DeleteProduct;
using TemplateProject.Application.Products.GetProductById;
using TemplateProject.Application.Products.GetProducts;
using TemplateProject.Application.Products.UpdateProduct;
using TemplateProject.Contracts.Common;
using TemplateProject.Contracts.Products;

namespace TemplateProject.Api.Endpoints.Products;

public sealed class ProductEndpoints : IEndpoint
{
    public void MapEndpoint(IEndpointRouteBuilder app)
    {
        var group = app.MapGroup("api/products").WithTags("Products");

        group.MapGet("/", GetProductsAsync)
            .WithName("GetProducts")
            .Produces<PagedResponse<ProductResponse>>(StatusCodes.Status200OK);

        group.MapGet("/{id:guid}", GetProductByIdAsync)
            .WithName("GetProductById")
            .Produces<ProductResponse>(StatusCodes.Status200OK)
            .ProducesProblem(StatusCodes.Status404NotFound);

        group.MapPost("/", CreateProductAsync)
            .WithName("CreateProduct")
            .Produces<ProductResponse>(StatusCodes.Status201Created)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapPut("/{id:guid}", UpdateProductAsync)
            .WithName("UpdateProduct")
            .Produces<ProductResponse>(StatusCodes.Status200OK)
            .ProducesValidationProblem()
            .ProducesProblem(StatusCodes.Status404NotFound)
            .ProducesProblem(StatusCodes.Status409Conflict);

        group.MapDelete("/{id:guid}", DeleteProductAsync)
            .WithName("DeleteProduct")
            .Produces(StatusCodes.Status204NoContent)
            .ProducesProblem(StatusCodes.Status404NotFound);
    }

    private static async Task<IResult> GetProductsAsync(
        IGetProductsQuery query,
        CancellationToken cancellationToken,
        int page = 1,
        int pageSize = 20)
    {
        var result = await query.ExecuteAsync(new PagedRequest(page, pageSize), cancellationToken);
        return Results.Ok(result.Value);
    }

    private static async Task<IResult> GetProductByIdAsync(
        Guid id,
        IGetProductByIdQuery query,
        CancellationToken cancellationToken)
    {
        var result = await query.ExecuteAsync(id, cancellationToken);
        return result.IsSuccess ? Results.Ok(result.Value) : result.ToProblem();
    }

    private static async Task<IResult> CreateProductAsync(
        CreateProductRequest request,
        ICreateProductService service,
        CancellationToken cancellationToken)
    {
        var result = await service.ExecuteAsync(request, cancellationToken);

        return result.IsSuccess
            ? Results.CreatedAtRoute("GetProductById", new { id = result.Value.Id }, result.Value)
            : result.ToProblem();
    }

    private static async Task<IResult> UpdateProductAsync(
        Guid id,
        UpdateProductRequest request,
        IUpdateProductService service,
        CancellationToken cancellationToken)
    {
        var result = await service.ExecuteAsync(new UpdateProductCommand(id, request), cancellationToken);
        return result.IsSuccess ? Results.Ok(result.Value) : result.ToProblem();
    }

    private static async Task<IResult> DeleteProductAsync(
        Guid id,
        IDeleteProductService service,
        CancellationToken cancellationToken)
    {
        var result = await service.ExecuteAsync(id, cancellationToken);
        return result.IsSuccess ? Results.NoContent() : result.ToProblem();
    }
}
