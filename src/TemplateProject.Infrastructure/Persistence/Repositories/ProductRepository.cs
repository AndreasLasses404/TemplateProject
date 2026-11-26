using Microsoft.EntityFrameworkCore;
using TemplateProject.Application.Repositories;
using TemplateProject.Domain.Products;

namespace TemplateProject.Infrastructure.Persistence.Repositories;

public sealed class ProductRepository : IProductRepository
{
    private readonly AppDbContext _dbContext;

    public ProductRepository(AppDbContext dbContext)
    {
        _dbContext = dbContext;
    }

    public Task<Product?> GetByIdAsync(Guid id, CancellationToken cancellationToken) =>
        _dbContext.Products.SingleOrDefaultAsync(p => p.Id == id, cancellationToken);

    public Task<bool> ExistsWithNameAsync(string name, Guid? excludingId, CancellationToken cancellationToken)
    {
        var query = _dbContext.Products.Where(p => p.Name == name);

        if (excludingId is not null)
        {
            query = query.Where(p => p.Id != excludingId);
        }

        return query.AnyAsync(cancellationToken);
    }

    public async Task<(IReadOnlyList<Product> Items, int TotalCount)> GetPagedAsync(int skip, int take, CancellationToken cancellationToken)
    {
        var query = _dbContext.Products.OrderBy(p => p.CreatedAtUtc);

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query.Skip(skip).Take(take).ToListAsync(cancellationToken);

        return (items, totalCount);
    }

    public void Add(Product product) => _dbContext.Products.Add(product);

    public void Remove(Product product) => _dbContext.Products.Remove(product);

    public Task SaveChangesAsync(CancellationToken cancellationToken) => _dbContext.SaveChangesAsync(cancellationToken);
}
