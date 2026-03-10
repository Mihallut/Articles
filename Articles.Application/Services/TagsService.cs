using Articles.Application.Contracts.Tags;
using Articles.Application.Interfaces.Repositories;
using Articles.Application.Interfaces.Services;
using Articles.Domain.Entities;
using AutoMapper;

namespace Articles.Application.Services;

public class TagsService : ITagsService
{
    private readonly ITagRepository _tagRepo;
    private readonly IMapper _mapper;

    public TagsService(ITagRepository tagRepo, IMapper mapper)
    {
        _tagRepo = tagRepo;
        _mapper = mapper;
    }

    public async Task<IReadOnlyList<TagDto>> GetAllAsync(CancellationToken ct = default)
    {
        var tags = await _tagRepo.GetAllAsync(ct);
        return _mapper.Map<List<TagDto>>(tags);
    }

    public async Task<TagDto?> GetByIdAsync(int id, CancellationToken ct = default)
    {
        var tag = await _tagRepo.GetByIdAsync(id, ct);
        return tag is null ? null : _mapper.Map<TagDto>(tag);
    }

    public async Task<CreateTagResult> CreateAsync(CreateTagDto dto, CancellationToken ct = default)
    {
        if (string.IsNullOrWhiteSpace(dto.Name))
            return new CreateTagResult(null, "ValidationError");

        var existing = await _tagRepo.GetByNameAsync(dto.Name.Trim(), ct);
        if (existing is not null)
            return new CreateTagResult(null, "Conflict");

        var tag = new Tag { Name = dto.Name.Trim() };
        tag = await _tagRepo.AddAsync(tag, ct);
        return new CreateTagResult(_mapper.Map<TagDto>(tag), null);
    }

    public async Task<UpdateTagResult> UpdateAsync(int id, UpdateTagDto dto, CancellationToken ct = default)
    {
        var tag = await _tagRepo.GetByIdAsync(id, ct);
        if (tag is null)
            return new UpdateTagResult(null, "NotFound");

        if (string.IsNullOrWhiteSpace(dto.Name))
            return new UpdateTagResult(null, "ValidationError");

        var existing = await _tagRepo.GetByNameAsync(dto.Name.Trim(), ct);
        if (existing is not null && existing.Id != id)
            return new UpdateTagResult(null, "Conflict");

        tag.Name = dto.Name.Trim();
        await _tagRepo.UpdateAsync(tag, ct);
        return new UpdateTagResult(_mapper.Map<TagDto>(tag), null);
    }

    public async Task<bool> DeleteAsync(int id, CancellationToken ct = default)
    {
        var tag = await _tagRepo.GetByIdAsync(id, ct);
        if (tag is null) return false;

        await _tagRepo.DeleteAsync(id, ct);
        return true;
    }
}
