using Articles.Application.Contracts.Tags;

namespace Articles.Application.Interfaces.Services;

public interface ITagsService
{
    Task<IReadOnlyList<TagDto>> GetAllAsync(CancellationToken ct = default);
    Task<TagDto?> GetByIdAsync(int id, CancellationToken ct = default);
    Task<CreateTagResult> CreateAsync(CreateTagDto dto, CancellationToken ct = default);
    Task<UpdateTagResult> UpdateAsync(int id, UpdateTagDto dto, CancellationToken ct = default);
    Task<bool> DeleteAsync(int id, CancellationToken ct = default);
}
