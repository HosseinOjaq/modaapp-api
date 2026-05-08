using ModaApp.Domain.Dtos.Pagination;

namespace ModaApp.Domain.Dtos.Products;

public record GetAllProductRequestDto
{
    public string? Title { get; init; }
    public int? CategoryId { get; init; }
    public int? BrandId { get; init; }
    public bool? Active { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
