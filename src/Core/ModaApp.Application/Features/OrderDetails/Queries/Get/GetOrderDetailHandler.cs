using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.OrderDetails.Queries;

public sealed class GetOrderDetailHandler(IOrderDetailRepository repository)
    : IRequestHandler<GetOrderDetailRequest, OperationResult<GetOrderDetailResponse?>>
{
    public async Task<OperationResult<GetOrderDetailResponse?>> Handle(GetOrderDetailRequest request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetAsNoTrackingAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        return new GetOrderDetailResponse
        {
            Id = entity.Id,
            OrderId = entity.OrderId,
            ProductId = entity.ProductId,
            ProductVariantId = entity.ProductVariantId,
            Count = entity.Count,
            Price = entity.Price
        };
    }
}
