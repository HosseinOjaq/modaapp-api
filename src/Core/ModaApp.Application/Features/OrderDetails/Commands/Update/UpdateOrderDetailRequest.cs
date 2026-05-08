namespace ModaApp.Application.Features.OrderDetails.Commands;

public record UpdateOrderDetailRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
    public int Count { get; init; }
    public decimal Price { get; init; }
}
