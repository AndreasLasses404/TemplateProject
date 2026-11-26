using TemplateProject.Contracts.Products;

namespace TemplateProject.Application.Services.UpdateProduct;

public sealed record UpdateProductCommand(Guid Id, UpdateProductRequest Body);
