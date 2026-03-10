using Articles.Application.Interfaces.Repositories;
using Articles.Domain.Entities;
using Articles.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Articles.Infrastructure.Repositories;

public class ProductRepository : IProductRepository
{
    private readonly ArticlesDbContext _db;

    public ProductRepository(ArticlesDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Product>> GetAllAsync(CancellationToken ct = default)
        => await _db.Products.OrderBy(p => p.Id).ToListAsync(ct);

    public async Task<Product?> GetByIdAsync(int id, CancellationToken ct = default)
        => await _db.Products.FindAsync([id], ct);

    public async Task<Product?> GetByExternalIdAsync(int externalId, CancellationToken ct = default)
        => await _db.Products.FirstOrDefaultAsync(p => p.ExternalId == externalId, ct);

    public async Task<Product> AddAsync(Product product, CancellationToken ct = default)
    {
        _db.Products.Add(product);
        await _db.SaveChangesAsync(ct);
        return product;
    }

    public async Task UpdateAsync(Product product, CancellationToken ct = default)
    {
        _db.Products.Update(product);
        await _db.SaveChangesAsync(ct);
    }
}
