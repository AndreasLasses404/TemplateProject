using TemplateProject.Application.Common;
using TemplateProject.Contracts.Products;

namespace TemplateProject.Application.Products.CreateProduct;

public interface ICreateProductService : IService<CreateProductRequest, ProductResponse>
{
}
