using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Orders.Queries;

public sealed class GetOrderHandler(IOrderRepository repository)
    : IRequestHandler<GetOrderRequest, OperationResult<GetOrderResponse?>>
{
    public async Task<OperationResult<GetOrderResponse?>> Handle(GetOrderRequest request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetAsNoTrackingAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.OrderNotFound);

        return new GetOrderResponse
        {
            Id = entity.Id,
            UserId = entity.UserId,
            OrderSum = entity.OrderSum,
            IsFinaly = entity.IsFinaly,
            CreateDate = entity.CreateDate,
            Code = entity.Code,
            IsCancelled = entity.IsCancelled,
            CancelledAtUtc = entity.CancelledAtUtc,
            CancelReason = entity.CancelReason
        };
    }
}
