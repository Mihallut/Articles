using Articles.Application.Contracts.Articles;
using Articles.Application.Contracts.Products;
using System.Net.Http.Json;
using System.Text.Json;

namespace Articles.Web.Services;

public record ArticlesResult(IReadOnlyList<ArticleDto> Articles, string? Error);

public class ArticlesApiClient
{
    private readonly IHttpClientFactory _httpClientFactory;
    private static readonly JsonSerializerOptions JsonOptions = new() { PropertyNameCaseInsensitive = true };

    public ArticlesApiClient(IHttpClientFactory httpClientFactory)
    {
        _httpClientFactory = httpClientFactory;
    }

    private HttpClient CreateClient() => _httpClientFactory.CreateClient("ArticlesApi");

    public async Task<ArticlesResult> GetAllAsync(string? tag = null, string? search = null, CancellationToken ct = default)
    {
        var client = CreateClient();
        var query = new List<string>();
        if (!string.IsNullOrWhiteSpace(tag)) query.Add($"tag={Uri.EscapeDataString(tag)}");
        if (!string.IsNullOrWhiteSpace(search)) query.Add($"search={Uri.EscapeDataString(search)}");
        var url = "api/articles" + (query.Count > 0 ? "?" + string.Join("&", query) : "");

        try
        {
            var response = await client.GetAsync(url, ct);
            if (!response.IsSuccessStatusCode)
            {
                return new ArticlesResult([], $"API повернув помилку: {(int)response.StatusCode}");
            }

            var result = await response.Content.ReadFromJsonAsync<List<ArticleDto>>(JsonOptions, ct);
            return new ArticlesResult(result ?? [], null);
        }
        catch
        {
            return new ArticlesResult([], "Не вдалося отримати дані від API.");
        }
    }

    public async Task<ArticleDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var client = CreateClient();
        return await client.GetFromJsonAsync<ArticleDto>($"api/articles/{id}", JsonOptions, ct);
    }

    public async Task<IReadOnlyList<ProductDto>> GetProductsAsync(CancellationToken ct = default)
    {
        var client = CreateClient();
        var result = await client.GetFromJsonAsync<List<ProductDto>>("api/products", JsonOptions, ct);
        return result ?? [];
    }

    public async Task<ProductDto?> GetProductByIdAsync(int id, CancellationToken ct = default)
    {
        var client = CreateClient();
        return await client.GetFromJsonAsync<ProductDto>($"api/products/{id}", JsonOptions, ct);
    }
}
