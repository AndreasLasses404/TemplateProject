using TemplateProject.Application.Common;
using TemplateProject.Contracts.Products;

namespace TemplateProject.Application.Services.UpdateProduct;

public interface IUpdateProductService : IService<UpdateProductCommand, ProductResponse>
{
}
