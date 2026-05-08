using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.OrderDetails.Commands;

public sealed class CreateOrderDetailHandler(IUnitOfWork uow, IOrderDetailRepository repository)
    : IRequestHandler<CreateOrderDetailRequest, OperationResult<CreateOrderDetailResponse>>
{
    public async Task<OperationResult<CreateOrderDetailResponse>> Handle(CreateOrderDetailRequest request, CancellationToken cancellationToken)
    {
        var entity = OrderDetail.Create(request.OrderId, request.ProductId, request.ProductVariantId, request.Count, request.Price);
        repository.Add(entity);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult<CreateOrderDetailResponse>.Fail();

        return new CreateOrderDetailResponse { Id = entity.Id };
    }
}
