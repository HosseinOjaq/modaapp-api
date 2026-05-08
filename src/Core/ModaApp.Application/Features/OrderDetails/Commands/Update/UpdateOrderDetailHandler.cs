using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.OrderDetails.Commands;

public sealed class UpdateOrderDetailHandler(IUnitOfWork uow, IOrderDetailRepository repository)
    : IRequestHandler<UpdateOrderDetailRequest, OperationResult>
{
    public async Task<OperationResult> Handle(UpdateOrderDetailRequest request, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        entity.Update(request.Count, request.Price);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult.Fail();

        return OperationResult.Success();
    }
}
