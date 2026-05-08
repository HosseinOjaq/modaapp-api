using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.Brands.Commands;

public sealed class UpdateBrandHandler(IUnitOfWork uow, IBrandRepository brandRepository)
    : IRequestHandler<UpdateBrandRequest, OperationResult>
{
    public async Task<OperationResult> Handle(UpdateBrandRequest request, CancellationToken cancellationToken)
    {
        var entity = await brandRepository.FindAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        entity.Update(request.Title.Trim(), request.CategoryId);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult.Fail();

        return OperationResult.Success();
    }
}
