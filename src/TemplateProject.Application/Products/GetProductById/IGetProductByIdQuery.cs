using TemplateProject.Application.Common;
using TemplateProject.Contracts.Products;

namespace TemplateProject.Application.Products.GetProductById;

public interface IGetProductByIdQuery : IQuery<Guid, ProductResponse>
{
}
