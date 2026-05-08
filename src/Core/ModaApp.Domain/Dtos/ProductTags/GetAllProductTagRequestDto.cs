using ModaApp.Domain.Dtos.Pagination;

namespace ModaApp.Domain.Dtos.ProductTags;

public record GetAllProductTagRequestDto
{
    public int? ProductId { get; init; }
    public int? TagId { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
