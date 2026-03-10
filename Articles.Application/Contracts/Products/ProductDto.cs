namespace Articles.Application.Contracts.Products;

public record ProductDto(
    int Id,
    int ExternalId,
    string Title,
    decimal Price,
    string Description,
    string Category,
    string ImageUrl,
    decimal Rating,
    int RatingCount,
    DateTime SyncedAt);
