namespace ModaApp.Application.Features.ShoppingItems.Queries;

public record GetAllShoppingItemRequest : IRequest<OperationResult<PagedResult<GetAllShoppingItemResponse>>>
{
    public int? UserId { get; init; }
    public int? ProductId { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
