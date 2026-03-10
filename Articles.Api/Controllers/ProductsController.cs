using Articles.Application.Contracts.Products;
using Articles.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Articles.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ProductsController : ControllerBase
{
    private readonly IProductsService _productsService;

    public ProductsController(IProductsService productsService)
    {
        _productsService = productsService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ProductDto>>> GetAll(CancellationToken ct = default)
    {
        var products = await _productsService.GetAllAsync(ct);
        return Ok(products);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ProductDto>> GetById(int id, CancellationToken ct = default)
    {
        var product = await _productsService.GetByIdAsync(id, ct);
        if (product is null)
            return NotFound();

        return Ok(product);
    }

    [HttpPost("sync")]
    public async Task<ActionResult<int>> SyncFromFakeStore(CancellationToken ct = default)
    {
        var count = await _productsService.SyncFromExternalSourceAsync(ct);
        return Ok(count);
    }
}
