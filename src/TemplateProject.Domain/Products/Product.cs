using TemplateProject.Domain.Common;
using TemplateProject.Domain.Exceptions;

namespace TemplateProject.Domain.Products;

public sealed class Product : AuditableEntity
{
    public const int MaxNameLength = 200;
    public const int MaxDescriptionLength = 2000;

    public string Name { get; private set; }

    public string Description { get; private set; }

    public decimal Price { get; private set; }

    private Product(Guid id, string name, string description, decimal price, DateTimeOffset createdAtUtc)
        : base(id, createdAtUtc)
    {
        Name = name;
        Description = description;
        Price = price;
    }

    // EF Core materialization.
    private Product()
        : base()
    {
        Name = string.Empty;
        Description = string.Empty;
    }

    public static Product Create(string name, string description, decimal price, DateTimeOffset utcNow)
    {
        ValidateName(name);
        ValidateDescription(description);
        ValidatePrice(price);

        return new Product(Guid.NewGuid(), name.Trim(), description.Trim(), price, utcNow);
    }

    public void UpdateDetails(string name, string description, decimal price, DateTimeOffset utcNow)
    {
        ValidateName(name);
        ValidateDescription(description);
        ValidatePrice(price);

        Name = name.Trim();
        Description = description.Trim();
        Price = price;
        MarkUpdated(utcNow);
    }

    private static void ValidateName(string name)
    {
        if (string.IsNullOrWhiteSpace(name))
        {
            throw new DomainException("Product name cannot be empty.");
        }

        if (name.Trim().Length > MaxNameLength)
        {
            throw new DomainException($"Product name cannot exceed {MaxNameLength} characters.");
        }
    }

    private static void ValidateDescription(string description)
    {
        if (description.Trim().Length > MaxDescriptionLength)
        {
            throw new DomainException($"Product description cannot exceed {MaxDescriptionLength} characters.");
        }
    }

    private static void ValidatePrice(decimal price)
    {
        if (price < 0)
        {
            throw new DomainException("Product price cannot be negative.");
        }
    }
}
