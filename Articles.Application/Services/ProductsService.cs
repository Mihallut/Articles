using Articles.Application.Contracts.Products;
using Articles.Application.Interfaces.Repositories;
using Articles.Application.Interfaces.Services;
using Articles.Domain.Entities;
using AutoMapper;

namespace Articles.Application.Services;

public class ProductsService : IProductsService
{
    private readonly IProductRepository _productRepo;
    private readonly IExternalProductSource _externalSource;
    private readonly IMapper _mapper;

    public ProductsService(IProductRepository productRepo, IExternalProductSource externalSource, IMapper mapper)
    {
        _productRepo = productRepo;
        _externalSource = externalSource;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<ProductDto>> GetAllAsync(CancellationToken ct = default)
    {
        var products = await _productRepo.GetAllAsync(ct);
        return _mapper.Map<List<ProductDto>>(products);
    }

    public async Task<ProductDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var product = await _productRepo.GetByIdAsync(id, ct);
        return product is null ? null : _mapper.Map<ProductDto>(product);
    }

    public async Task<int> SyncFromExternalSourceAsync(CancellationToken ct = default)
    {
        var externalProducts = await _externalSource.GetProductsAsync(ct);
        var syncedAt = DateTime.UtcNow;
        var count = 0;

        foreach (var ep in externalProducts)
        {
            var existing = await _productRepo.GetByExternalIdAsync(ep.Id, ct);
            var product = existing ?? new Product { ExternalId = ep.Id };

            product.Title = ep.Title;
            product.Price = ep.Price;
            product.Description = ep.Description;
            product.Category = ep.Category;
            product.ImageUrl = ep.ImageUrl;
            product.Rating = ep.Rating;
            product.RatingCount = ep.RatingCount;
            product.SyncedAt = syncedAt;

            if (existing is null)
            {
                await _productRepo.AddAsync(product, ct);
                count++;
            }
            else
            {
                await _productRepo.UpdateAsync(product, ct);
            }
        }

        return count;
    }
}
