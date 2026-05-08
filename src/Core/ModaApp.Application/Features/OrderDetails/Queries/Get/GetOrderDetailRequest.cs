namespace ModaApp.Application.Features.OrderDetails.Queries;

public record GetOrderDetailRequest : IRequest<OperationResult<GetOrderDetailResponse?>>
{
    public int Id { get; init; }
}
