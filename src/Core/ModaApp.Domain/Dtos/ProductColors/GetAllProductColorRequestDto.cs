using ModaApp.Domain.Dtos.Pagination;

namespace ModaApp.Domain.Dtos.ProductColors;

public record GetAllProductColorRequestDto
{
    public string? Title { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
