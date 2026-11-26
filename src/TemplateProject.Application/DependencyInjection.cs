using Microsoft.Extensions.DependencyInjection;
using TemplateProject.Application.Products.CreateProduct;
using TemplateProject.Application.Products.DeleteProduct;
using TemplateProject.Application.Products.GetProductById;
using TemplateProject.Application.Products.GetProducts;
using TemplateProject.Application.Products.UpdateProduct;

namespace TemplateProject.Application;

public static class DependencyInjection
{
    public static IServiceCollection AddApplication(this IServiceCollection services)
    {
        services.AddSingleton(TimeProvider.System);

        services.AddScoped<IGetProductByIdQuery, GetProductByIdQuery>();
        services.AddScoped<IGetProductsQuery, GetProductsQuery>();
        services.AddScoped<ICreateProductService, CreateProductService>();
        services.AddScoped<IUpdateProductService, UpdateProductService>();
        services.AddScoped<IDeleteProductService, DeleteProductService>();

        return services;
    }
}
