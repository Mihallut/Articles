using System.Net.Http.Json;
using Articles.Application.Contracts.Products;
using Articles.Application.Interfaces.Services;

namespace Articles.Infrastructure.Services;

public class FakeStoreProductSource : IExternalProductSource
{
    private readonly HttpClient _http;

    public FakeStoreProductSource(HttpClient http)
    {
        _http = http;
        _http.BaseAddress = new Uri("https://fakestoreapi.com");
    }

    public async Task<IReadOnlyList<ExternalProductData>> GetProductsAsync(CancellationToken ct = default)
    {
        var products = await _http.GetFromJsonAsync<List<FakeStoreProduct>>("/products", ct);
        if (products is null) return [];

        return products.Select(p => new ExternalProductData(
            p.Id, p.Title, p.Price, p.Description, p.Category,
            p.Image, p.Rating.Rate, p.Rating.Count)).ToList();
    }

    private record FakeStoreProduct(int Id, string Title, decimal Price, string Description, string Category, string Image, FakeStoreRating Rating);
    private record FakeStoreRating(decimal Rate, int Count);
}
