using Microsoft.Extensions.DependencyInjection;
using TemplateProject.Application.Queries.GetProductById;
using TemplateProject.Application.Queries.GetProducts;
using TemplateProject.Application.Services.CreateProduct;
using TemplateProject.Application.Services.DeleteProduct;
using TemplateProject.Application.Services.UpdateProduct;

namespace TemplateProject.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddScoped<IGetProductByIdQuery, GetProductByIdQuery>();
        services.AddScoped<IGetProductsQuery, GetProductsQuery>();
        services.AddScoped<ICreateProductService, CreateProductService>();
        services.AddScoped<IUpdateProductService, UpdateProductService>();
        services.AddScoped<IDeleteProductService, DeleteProductService>();

        return services;
    }
}
