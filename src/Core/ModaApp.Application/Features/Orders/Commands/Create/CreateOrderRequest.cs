namespace ModaApp.Application.Features.Orders.Commands;

public record CreateOrderRequest : IRequest<OperationResult<CreateOrderResponse>>
{
    public int UserId { get; init; }
    public decimal OrderSum { get; init; }
    public bool IsFinaly { get; init; }
}
