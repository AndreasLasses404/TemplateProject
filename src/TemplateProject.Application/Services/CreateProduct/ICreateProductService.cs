using TemplateProject.Application.Common;
using TemplateProject.Contracts.Products;

namespace TemplateProject.Application.Services.CreateProduct;

public interface ICreateProductService : IService<CreateProductRequest, ProductResponse>
{
}
