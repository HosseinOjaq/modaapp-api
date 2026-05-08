using ModaApp.Domain.Dtos.Pagination;

namespace ModaApp.Domain.Dtos.ShoppingItems;

public record GetAllShoppingItemRequestDto
{
    public int? UserId { get; init; }
    public int? ProductId { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
