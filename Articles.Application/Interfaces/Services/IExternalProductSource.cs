using Articles.Application.Contracts.Products;

namespace Articles.Application.Interfaces.Services;

public interface IExternalProductSource
{
    Task<IReadOnlyList<ExternalProductData>> GetProductsAsync(CancellationToken ct = default);
}
