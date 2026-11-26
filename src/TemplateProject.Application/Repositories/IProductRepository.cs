using TemplateProject.Domain.Products;

namespace TemplateProject.Application.Repositories;

/// <summary>
/// All database access for <see cref="Product"/> is confined behind this interface.
/// The Application layer depends only on this abstraction (Dependency Inversion);
/// Infrastructure provides the EF Core-backed implementation.
/// </summary>
public interface IProductRepository
{
    Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<bool> ExistsWithNameAsync(string name, Guid? excludingId, CancellationToken cancellationToken);

    Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(int skip, int take, CancellationToken cancellationToken);

    void Add(Product product);

    void Remove(Product product);

    Task SaveChangesAsync(CancellationToken cancellationToken);
}
