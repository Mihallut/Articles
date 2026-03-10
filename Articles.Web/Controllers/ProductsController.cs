using Articles.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Articles.Web.Controllers;

public class ProductsController : Controller
{
    private readonly ArticlesApiClient _api;

    public ProductsController(ArticlesApiClient api)
    {
        _api = api;
    }

    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var products = await _api.GetProductsAsync(ct);
        return View(products);
    }

    [Route("products/{id:int}")]
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var product = await _api.GetProductByIdAsync(id, ct);
        if (product is null)
            return NotFound();

        return View(product);
    }
}
