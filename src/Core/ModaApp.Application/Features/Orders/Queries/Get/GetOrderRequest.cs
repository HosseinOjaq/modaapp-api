namespace ModaApp.Application.Features.Orders.Queries;

public record GetOrderRequest : IRequest<OperationResult<GetOrderResponse?>>
{
    public int Id { get; init; }
}
