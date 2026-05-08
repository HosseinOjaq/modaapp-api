using ModaApp.Domain.Dtos.Pagination;

namespace ModaApp.Domain.Dtos.Brands;

public record GetAllBrandRequestDto
{
    public string? Title { get; init; }
    public int? CategoryId { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
