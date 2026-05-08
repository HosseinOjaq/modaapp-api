using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.Categories.Commands;

public sealed class DeleteCategoryHandler(IUnitOfWork uow, ICategoryRepository categoryRepository)
    : IRequestHandler<DeleteCategoryRequest, OperationResult>
{
    public async Task<OperationResult> Handle(DeleteCategoryRequest request, CancellationToken cancellationToken)
    {
        var entity = await categoryRepository.FindAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        if (await categoryRepository.AnyChildAsync(request.Id, cancellationToken))
            return ErrorModel.Create("HasChildren", ValidationMessages.CategoryHasChildren);

        if (await categoryRepository.HasDependenciesAsync(request.Id, cancellationToken))
            return ErrorModel.Create("InUse", ValidationMessages.CategoryInUse);

        categoryRepository.Delete(entity);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult.Fail();

        return OperationResult.Success();
    }
}
