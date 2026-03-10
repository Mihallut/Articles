using Articles.Application.Contracts.Tags;
using Articles.Application.Interfaces.Services;
using Microsoft.AspNetCore.Mvc;

namespace Articles.Api.Controllers;

[ApiController]
[Route("api/[controller]")]
public class TagsController : ControllerBase
{
    private readonly ITagsService _tagsService;

    public TagsController(ITagsService tagsService)
    {
        _tagsService = tagsService;
    }

    [HttpGet]
    public async Task<ActionResult<IEnumerable<TagDto>>> GetAll(CancellationToken ct = default)
    {
        var tags = await _tagsService.GetAllAsync(ct);
        return Ok(tags);
    }

    [HttpGet("{id:int}")]
    public async Task<ActionResult<TagDto>> GetById(int id, CancellationToken ct = default)
    {
        var tag = await _tagsService.GetByIdAsync(id, ct);
        if (tag is null)
            return NotFound();

        return Ok(tag);
    }

    [HttpPost]
    public async Task<ActionResult<TagDto>> Create([FromBody] CreateTagDto dto, CancellationToken ct = default)
    {
        var result = await _tagsService.CreateAsync(dto, ct);
        if (result.Error == "ValidationError")
            return BadRequest("Name is required");
        if (result.Error == "Conflict")
            return Conflict($"Tag '{dto.Name}' already exists");

        return CreatedAtAction(nameof(GetById), new { id = result.Tag!.Id }, result.Tag);
    }

    [HttpPut("{id:int}")]
    public async Task<ActionResult<TagDto>> Update(int id, [FromBody] UpdateTagDto dto, CancellationToken ct = default)
    {
        var result = await _tagsService.UpdateAsync(id, dto, ct);
        if (result.Error == "NotFound")
            return NotFound();
        if (result.Error == "ValidationError")
            return BadRequest("Name is required");
        if (result.Error == "Conflict")
            return Conflict($"Tag '{dto.Name}' already exists");

        return Ok(result.Tag);
    }

    [HttpDelete("{id:int}")]
    public async Task<IActionResult> Delete(int id, CancellationToken ct = default)
    {
        if (!await _tagsService.DeleteAsync(id, ct))
            return NotFound();

        return NoContent();
    }
}
