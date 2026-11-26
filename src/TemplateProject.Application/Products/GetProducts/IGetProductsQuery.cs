using TemplateProject.Application.Common;
using TemplateProject.Contracts.Common;
using TemplateProject.Contracts.Products;

namespace TemplateProject.Application.Products.GetProducts;

public interface IGetProductsQuery : IQuery<PagedRequest, PagedResponse<ProductResponse>>
{
}
