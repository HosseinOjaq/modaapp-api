using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.Checkout.Commands;

public sealed class RemoveCartLineHandler(IUnitOfWork uow, IShoppingItemRepository repository)
    : IRequestHandler<RemoveCartLineRequest, OperationResult>
{
    public async Task<OperationResult> Handle(RemoveCartLineRequest request, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(request.ShoppingItemId);
        if (entity is null || entity.UserId != request.UserId)
            return ErrorModel.Create("NotFound", ValidationMessages.CartLineNotFound);

        repository.Delete(entity);

        var save = await uow.SaveChangesAsync(cancellationToken);
        return save.IsSuccess ? OperationResult.Success() : OperationResult.Fail();
    }
}
