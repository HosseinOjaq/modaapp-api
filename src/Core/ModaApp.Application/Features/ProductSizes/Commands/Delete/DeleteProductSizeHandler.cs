using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.ProductSizes.Commands;

public sealed class DeleteProductSizeHandler(IUnitOfWork uow, IProductSizeRepository repository)
    : IRequestHandler<DeleteProductSizeRequest, OperationResult>
{
    public async Task<OperationResult> Handle(DeleteProductSizeRequest request, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        if (await repository.HasVariantsAsync(request.Id, cancellationToken))
            return ErrorModel.Create("InUse", ValidationMessages.ProductSizeInUse);

        repository.Delete(entity);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult.Fail();

        return OperationResult.Success();
    }
}
