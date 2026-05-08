namespace ModaApp.Application.Features.Checkout.Commands;

public record PlaceOrderFromCartRequest : IRequest<OperationResult<PlaceOrderFromCartResponse>>
{
    public int UserId { get; init; }
    public bool IsFinaly { get; init; }
}
