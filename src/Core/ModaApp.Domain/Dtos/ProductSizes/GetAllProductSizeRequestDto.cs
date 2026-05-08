using ModaApp.Domain.Dtos.Pagination;

namespace ModaApp.Domain.Dtos.ProductSizes;

public record GetAllProductSizeRequestDto
{
    public string? Title { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
