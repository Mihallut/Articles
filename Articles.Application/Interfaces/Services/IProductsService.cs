using Articles.Application.Contracts.Products;

namespace Articles.Application.Interfaces.Services;

public interface IProductsService
{
    Task<IReadOnlyList<ProductDto>> GetAllAsync(CancellationToken ct = default);
    Task<ProductDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<int> SyncFromExternalSourceAsync(CancellationToken ct = default);
}
