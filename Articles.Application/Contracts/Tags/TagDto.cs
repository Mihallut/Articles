namespace Articles.Application.Contracts.Tags;

public record TagDto(int Id, string Name);

public record CreateTagDto(string Name);

public record UpdateTagDto(string Name);

public record CreateTagResult(TagDto? Tag, string? Error);

public record UpdateTagResult(TagDto? Tag, string? Error);
