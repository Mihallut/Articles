using Articles.Application.Contracts.Articles;

namespace Articles.Application.Interfaces.Services;

public interface IArticlesService
{
    Task<IReadOnlyList<ArticleDto>> GetAllAsync(string? tag = null, string? search = null, CancellationToken ct = default);
    Task<ArticleDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<ArticleDto> CreateAsync(CreateArticleDto dto, CancellationToken ct = default);
    Task<ArticleDto?> UpdateAsync(int id, UpdateArticleDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
