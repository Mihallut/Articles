using Articles.Application.Interfaces.Repositories;
using Articles.Domain.Entities;
using Articles.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Articles.Infrastructure.Repositories;

public class ArticleRepository : IArticleRepository
{
    private readonly ArticlesDbContext _db;

    public ArticleRepository(ArticlesDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Article>> GetAllAsync(string? tag = null, string? search = null, CancellationToken ct = default)
    {
        var query = _db.Articles.Include(a => a.Tags).AsQueryable();

        if (!string.IsNullOrWhiteSpace(tag))
            query = query.Where(a => a.Tags.Any(t => t.Name == tag));

        if (!string.IsNullOrWhiteSpace(search))
            query = query.Where(a => a.Title.Contains(search));

        return await query.OrderByDescending(a => a.CreatedAt).ToListAsync(ct);
    }

    public async Task<Article?> GetByIdAsync(int id, CancellationToken ct = default)
        => await _db.Articles.Include(a => a.Tags).FirstOrDefaultAsync(a => a.Id == id, ct);

    public async Task<Article> AddAsync(Article article, CancellationToken ct = default)
    {
        _db.Articles.Add(article);
        await _db.SaveChangesAsync(ct);
        return article;
    }

    public async Task UpdateAsync(Article article, CancellationToken ct = default)
    {
        _db.Articles.Update(article);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var article = await _db.Articles.FindAsync([id], ct);
        if (article is not null)
        {
            _db.Articles.Remove(article);
            await _db.SaveChangesAsync(ct);
        }
    }
}
