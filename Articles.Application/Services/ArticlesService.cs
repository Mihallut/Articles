using Articles.Application.Contracts.Articles;
using Articles.Application.Interfaces.Repositories;
using Articles.Application.Interfaces.Services;
using Articles.Domain.Entities;
using AutoMapper;

namespace Articles.Application.Services;

public class ArticlesService : IArticlesService
{
    private readonly IArticleRepository _articleRepo;
    private readonly ITagRepository _tagRepo;
    private readonly IMapper _mapper;

    public ArticlesService(IArticleRepository articleRepo, ITagRepository tagRepo, IMapper mapper)
    {
        _articleRepo = articleRepo;
        _tagRepo = tagRepo;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<ArticleDto>> GetAllAsync(string? tag = null, string? search = null, CancellationToken ct = default)
    {
        var articles = await _articleRepo.GetAllAsync(tag, search, ct);
        return _mapper.Map<List<ArticleDto>>(articles);
    }

    public async Task<ArticleDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var article = await _articleRepo.GetByIdAsync(id, ct);
        return article is null ? null : _mapper.Map<ArticleDto>(article);
    }

    public async Task<ArticleDto> CreateAsync(CreateArticleDto dto, CancellationToken ct = default)
    {
        var article = new Article
        {
            Title = dto.Title,
            Text = dto.Text,
            CreatedAt = DateTime.UtcNow,
            IsPublished = dto.IsPublished
        };

        await AssignTagsByIdsAsync(article, dto.TagIds ?? [], ct);
        article = await _articleRepo.AddAsync(article, ct);

        return _mapper.Map<ArticleDto>(article);
    }

    public async Task<ArticleDto?> UpdateAsync(int id, UpdateArticleDto dto, CancellationToken ct = default)
    {
        var article = await _articleRepo.GetByIdAsync(id, ct);
        if (article is null) return null;

        article.Title = dto.Title;
        article.Text = dto.Text;
        article.IsPublished = dto.IsPublished;

        article.Tags.Clear();
        await AssignTagsByIdsAsync(article, dto.TagIds ?? [], ct);

        await _articleRepo.UpdateAsync(article, ct);
        return _mapper.Map<ArticleDto>(article);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var article = await _articleRepo.GetByIdAsync(id, ct);
        if (article is null) return false;

        await _articleRepo.DeleteAsync(id, ct);
        return true;
    }

    private async Task AssignTagsByIdsAsync(Article article, IEnumerable<int> tagIds, CancellationToken ct)
    {
        var tags = await _tagRepo.GetByIdsAsync(tagIds, ct);
        foreach (var tag in tags)
            article.Tags.Add(tag);
    }
}
