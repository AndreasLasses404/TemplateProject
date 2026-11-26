using TemplateProject.Application.Common;
using TemplateProject.Contracts.Products;

namespace TemplateProject.Application.Queries.GetProductById;

public interface IGetProductByIdQuery : IQuery<Guid, ProductResponse>
{
}
