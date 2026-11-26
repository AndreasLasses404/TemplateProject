namespace TemplateProject.Contracts.Products;

public sealed record ProductResponse(
    Guid Id,
    string Name,
    string Description,
    decimal Price,
    DateTimeOffset CreatedAtUtc,
    DateTimeOffset? UpdatedAtUtc);
