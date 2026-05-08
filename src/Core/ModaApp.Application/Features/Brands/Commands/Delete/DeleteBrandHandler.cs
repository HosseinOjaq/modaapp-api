using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.Brands.Commands;

public sealed class DeleteBrandHandler(IUnitOfWork uow, IBrandRepository brandRepository)
    : IRequestHandler<DeleteBrandRequest, OperationResult>
{
    public async Task<OperationResult> Handle(DeleteBrandRequest request, CancellationToken cancellationToken)
    {
        var entity = await brandRepository.FindAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        if (await brandRepository.HasProductsAsync(request.Id, cancellationToken))
            return ErrorModel.Create("InUse", ValidationMessages.BrandHasProducts);

        brandRepository.Delete(entity);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult.Fail();

        return OperationResult.Success();
    }
}
