namespace Articles.Domain.Entities;

public class Product
{
    public int Id { get; set; }
    public int ExternalId { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Category { get; set; } = string.Empty;
    public string ImageUrl { get; set; } = string.Empty;
    public decimal Rating { get; set; }
    public int RatingCount { get; set; }
    public DateTime SyncedAt { get; set; }
}
