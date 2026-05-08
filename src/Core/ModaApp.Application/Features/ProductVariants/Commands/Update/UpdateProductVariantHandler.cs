using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.ProductVariants.Commands;

public sealed class UpdateProductVariantHandler(IUnitOfWork uow, IProductVariantRepository variantRepository)
    : IRequestHandler<UpdateProductVariantRequest, OperationResult>
{
    public async Task<OperationResult> Handle(UpdateProductVariantRequest request, CancellationToken cancellationToken)
    {
        var entity = await variantRepository.FindAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        entity.Update(request.ProductSizeId, request.ProductColorId, request.Price, request.Count);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult.Fail();

        return OperationResult.Success();
    }
}
