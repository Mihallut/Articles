namespace Articles.Application.Contracts.Products;

public record ExternalProductData(int Id, string Title, decimal Price, string Description, string Category, string ImageUrl, decimal Rating, int RatingCount);
