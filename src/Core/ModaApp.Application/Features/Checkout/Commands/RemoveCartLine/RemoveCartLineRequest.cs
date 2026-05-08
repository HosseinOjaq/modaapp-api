namespace ModaApp.Application.Features.Checkout.Commands;

public record RemoveCartLineRequest : IRequest<OperationResult>
{
    public int UserId { get; init; }
    public int ShoppingItemId { get; init; }
}
