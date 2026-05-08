namespace ModaApp.Application.Features.Orders.Queries;

public record GetAllOrderRequest : IRequest<OperationResult<PagedResult<GetAllOrderResponse>>>
{
    public int? UserId { get; init; }
    public bool? IsFinaly { get; init; }
    public int? Code { get; init; }
    public bool? IsCancelled { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
