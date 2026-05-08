using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.ProductVariants.Commands;

public sealed class DeleteProductVariantHandler(IUnitOfWork uow, IProductVariantRepository variantRepository)
    : IRequestHandler<DeleteProductVariantRequest, OperationResult>
{
    public async Task<OperationResult> Handle(DeleteProductVariantRequest request, CancellationToken cancellationToken)
    {
        var entity = await variantRepository.FindAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        variantRepository.Delete(entity);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult.Fail();

        return OperationResult.Success();
    }
}
