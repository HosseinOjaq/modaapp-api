using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.Orders.Commands;

public sealed class UpdateOrderHandler(IUnitOfWork uow, IOrderRepository repository)
    : IRequestHandler<UpdateOrderRequest, OperationResult>
{
    public async Task<OperationResult> Handle(UpdateOrderRequest request, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.OrderNotFound);

        if (entity.IsCancelled)
            return ErrorModel.Create("OrderCancelled", ValidationMessages.OrderAlreadyCancelled);

        entity.Update(request.OrderSum, request.IsFinaly);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult.Fail();

        return OperationResult.Success();
    }
}
