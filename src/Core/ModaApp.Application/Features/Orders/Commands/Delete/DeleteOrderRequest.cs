namespace ModaApp.Application.Features.Orders.Commands;

public record DeleteOrderRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
}
