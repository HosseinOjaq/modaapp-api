namespace ModaApp.Application.Features.ShoppingItems.Commands;

public record DeleteShoppingItemRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
}
