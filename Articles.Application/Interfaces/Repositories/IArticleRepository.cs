using Articles.Domain.Entities;

namespace Articles.Application.Interfaces.Repositories;

public interface IArticleRepository
{
    Task<IReadOnlyList<Article>> GetAllAsync(string? tag = null, string? search = null, CancellationToken ct = default);
    Task<Article?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<Article> AddAsync(Article article, CancellationToken ct = default);
    Task UpdateAsync(Article article, CancellationToken ct = default);
    Task DeleteAsync(int id, CancellationToken ct = default);
}
