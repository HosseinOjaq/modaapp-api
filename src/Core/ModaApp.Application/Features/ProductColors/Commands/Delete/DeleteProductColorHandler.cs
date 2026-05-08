using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.ProductColors.Commands;

public sealed class DeleteProductColorHandler(IUnitOfWork uow, IProductColorRepository repository)
    : IRequestHandler<DeleteProductColorRequest, OperationResult>
{
    public async Task<OperationResult> Handle(DeleteProductColorRequest request, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        if (await repository.HasVariantsAsync(request.Id, cancellationToken))
            return ErrorModel.Create("InUse", ValidationMessages.ProductColorInUse);

        repository.Delete(entity);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult.Fail();

        return OperationResult.Success();
    }
}
