using Articles.Application.Contracts.Articles;
using Articles.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Articles.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class ArticlesController : ControllerBase
{
    private readonly IArticlesService _articlesService;

    public ArticlesController(IArticlesService articlesService)
    {
        _articlesService = articlesService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<ArticleDto>>> GetAll(
        [FromQuery] string? tag = null,
        [FromQuery] string? search = null,
        CancellationToken ct = default)
    {
        var articles = await _articlesService.GetAllAsync(tag, search, ct);
        return Ok(articles);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ArticleDto>> GetById(int id, CancellationToken ct = default)
    {
        var article = await _articlesService.GetByIdAsync(id, ct);
        if (article is null)
            return NotFound();

        return Ok(article);
    }

    [HttpPost]
    public async Task<ActionResult<ArticleDto>> Create([FromBody] CreateArticleDto dto, CancellationToken ct = default)
    {
        var article = await _articlesService.CreateAsync(dto, ct);
        return CreatedAtAction(nameof(GetById), new { id = article.Id }, article);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<ArticleDto>> Update(int id, [FromBody] UpdateArticleDto dto, CancellationToken ct = default)
    {
        var article = await _articlesService.UpdateAsync(id, dto, ct);
        if (article is null)
            return NotFound();

        return Ok(article);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
    {
        if (!await _articlesService.DeleteAsync(id, ct))
            return NotFound();

        return NoContent();
    }
}
