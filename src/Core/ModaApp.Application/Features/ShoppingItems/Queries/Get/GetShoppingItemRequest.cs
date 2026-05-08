namespace ModaApp.Application.Features.ShoppingItems.Queries;

public record GetShoppingItemRequest : IRequest<OperationResult<GetShoppingItemResponse?>>
{
    public int Id { get; init; }
}
