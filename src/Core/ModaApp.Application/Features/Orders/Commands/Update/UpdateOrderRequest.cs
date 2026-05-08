namespace ModaApp.Application.Features.Orders.Commands;

public record UpdateOrderRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
    public decimal OrderSum { get; init; }
    public bool IsFinaly { get; init; }
}
