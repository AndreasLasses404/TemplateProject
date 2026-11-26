using TemplateProject.Contracts.Products;

namespace TemplateProject.Application.Products.UpdateProduct;

public sealed record UpdateProductCommand(Guid Id, UpdateProductRequest Body);
