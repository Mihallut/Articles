namespace Articles.Application.Contracts.Articles;

public record ArticleDto(
    int Id,
    string Title,
    string Text,
    DateTime CreatedAt,
    bool IsPublished,
    IReadOnlyList<Contracts.Tags.TagDto> Tags);

public record CreateArticleDto(
    string Title,
    string Text,
    bool IsPublished,
    IReadOnlyList<int>? TagIds);

public record UpdateArticleDto(
    string Title,
    string Text,
    bool IsPublished,
    IReadOnlyList<int>? TagIds);
