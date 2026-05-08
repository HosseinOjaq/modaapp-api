namespace ModaApp.Application.Features.OrderDetails.Commands;

public record DeleteOrderDetailRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
}
