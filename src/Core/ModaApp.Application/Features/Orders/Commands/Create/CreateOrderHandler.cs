using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.Orders.Commands;

public sealed class CreateOrderHandler(IUnitOfWork uow, IOrderRepository repository)
    : IRequestHandler<CreateOrderRequest, OperationResult<CreateOrderResponse>>
{
    public async Task<OperationResult<CreateOrderResponse>> Handle(CreateOrderRequest request, CancellationToken cancellationToken)
    {
        var code = await repository.ReserveNextOrderCodeAsync(cancellationToken);
        var entity = Order.Create(request.UserId, request.OrderSum, request.IsFinaly, code);
        repository.Add(entity);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult<CreateOrderResponse>.Fail();

        return new CreateOrderResponse { Id = entity.Id, Code = entity.Code };
    }
}
