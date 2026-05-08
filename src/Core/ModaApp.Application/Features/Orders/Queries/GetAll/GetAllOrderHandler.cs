using ModaApp.Domain.Dtos.Orders;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Orders.Queries;

public sealed class GetAllOrderHandler(IOrderRepository repository)
    : IRequestHandler<GetAllOrderRequest, OperationResult<PagedResult<GetAllOrderResponse>>>
{
    public async Task<OperationResult<PagedResult<GetAllOrderResponse>>> Handle(GetAllOrderRequest request, CancellationToken cancellationToken)
    {
        var dto = new GetAllOrderRequestDto
        {
            UserId = request.UserId,
            IsFinaly = request.IsFinaly,
            Code = request.Code,
            IsCancelled = request.IsCancelled,
            Pagination = request.Pagination
        };
        var page = await repository.GetAllAsync(dto);
        var items = page.Items.Select(x => new GetAllOrderResponse
        {
            Id = x.Id,
            UserId = x.UserId,
            OrderSum = x.OrderSum,
            IsFinaly = x.IsFinaly,
            CreateDate = x.CreateDate,
            Code = x.Code,
            IsCancelled = x.IsCancelled,
            CancelledAtUtc = x.CancelledAtUtc,
            CancelReason = x.CancelReason
        }).ToList();

        return PagedResult<GetAllOrderResponse>.Create(items, page);
    }
}
