using Articles.Application.Interfaces.Repositories;
using Articles.Domain.Entities;
using Articles.Infrastructure;
using Microsoft.EntityFrameworkCore;

namespace Articles.Infrastructure.Repositories;

public class TagRepository : ITagRepository
{
    private readonly ArticlesDbContext _db;

    public TagRepository(ArticlesDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Tag>> GetAllAsync(CancellationToken ct = default)
        => await _db.Tags.OrderBy(t => t.Name).ToListAsync(ct);

    public async Task<Tag?> GetByIdAsync(int id, CancellationToken ct = default)
        => await _db.Tags.FindAsync([id], ct);

    public async Task<Tag?> GetByNameAsync(string name, CancellationToken ct = default)
        => await _db.Tags.FirstOrDefaultAsync(t => t.Name == name, ct);

    public async Task<IReadOnlyList<Tag>> GetByIdsAsync(IEnumerable<int> ids, CancellationToken ct = default)
    {
        var idList = ids.Distinct().Where(i => i > 0).ToList();
        if (idList.Count == 0) return [];
        return await _db.Tags.Where(t => idList.Contains(t.Id)).ToListAsync(ct);
    }

    public async Task<Tag> AddAsync(Tag tag, CancellationToken ct = default)
    {
        _db.Tags.Add(tag);
        await _db.SaveChangesAsync(ct);
        return tag;
    }

    public async Task UpdateAsync(Tag tag, CancellationToken ct = default)
    {
        _db.Tags.Update(tag);
        await _db.SaveChangesAsync(ct);
    }

    public async Task DeleteAsync(int id, CancellationToken ct = default)
    {
        var tag = await _db.Tags.Include(t => t.Articles).FirstOrDefaultAsync(t => t.Id == id, ct);
        if (tag is not null)
        {
            _db.Tags.Remove(tag);
            await _db.SaveChangesAsync(ct);
        }
    }
}
