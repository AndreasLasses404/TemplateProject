using System.ComponentModel.DataAnnotations;

namespace TemplateProject.Contracts.Products;

public sealed class UpdateProductRequest
{
    [Required]
    [MaxLength(200)]
    public string Name { get; init; } = string.Empty;

    [MaxLength(2000)]
    public string Description { get; init; } = string.Empty;

    [Range(0, double.MaxValue)]
    public decimal Price { get; init; }
}
