namespace ModaApp.Application.Features.OrderDetails.Queries;

public record GetAllOrderDetailRequest : IRequest<OperationResult<PagedResult<GetAllOrderDetailResponse>>>
{
    public int? OrderId { get; init; }
    public int? ProductId { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
