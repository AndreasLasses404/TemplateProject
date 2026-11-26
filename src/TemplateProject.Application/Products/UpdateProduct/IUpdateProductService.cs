using TemplateProject.Application.Common;
using TemplateProject.Contracts.Products;

namespace TemplateProject.Application.Products.UpdateProduct;

public interface IUpdateProductService : IService<UpdateProductCommand, ProductResponse>
{
}
