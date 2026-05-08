using ModaApp.Domain.Dtos.Pagination;

namespace ModaApp.Domain.Dtos.ProductLikes;

public record GetAllProductLikeRequestDto
{
    public int? ProductId { get; init; }
    public int? UserId { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
