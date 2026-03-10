using Articles.Web.Services;
using Microsoft.AspNetCore.Mvc;

namespace Articles.Web.Controllers;

public class ArticlesController : Controller
{
    private readonly ArticlesApiClient _api;

    public ArticlesController(ArticlesApiClient api)
    {
        _api = api;
    }

    [HttpGet]
    [Route("articles")]
    public async Task<IActionResult> Index(CancellationToken ct)
    {
        var result = await _api.GetAllAsync(ct: ct);
        return View("Index", result);
    }

    [Route("articles/tag/{tag}")]
    public async Task<IActionResult> ByTag(string tag, CancellationToken ct)
    {
        ViewData["Tag"] = tag;
        var result = await _api.GetAllAsync(tag: tag, ct: ct);
        return View("Index", result);
    }

    [HttpGet]
    [Route("articles/search")]
    public async Task<IActionResult> Search(string? q, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(q))
            return RedirectToAction(nameof(Index));
        ViewData["SearchQuery"] = q;
        var result = await _api.GetAllAsync(search: q, ct: ct);
        return View("Index", result);
    }

    [Route("articles/{id:int}")]
    public async Task<IActionResult> Details(int id, CancellationToken ct)
    {
        var article = await _api.GetByIdAsync(id, ct);
        if (article is null)
            return NotFound();

        return View(article);
    }
}
