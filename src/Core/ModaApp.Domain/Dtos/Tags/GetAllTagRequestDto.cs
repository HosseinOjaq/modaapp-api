using ModaApp.Domain.Dtos.Pagination;

namespace ModaApp.Domain.Dtos.Tags;

public record GetAllTagRequestDto
{
    public string? Title { get; init; }
    public bool? IsActive { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
