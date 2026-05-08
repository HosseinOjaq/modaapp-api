using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.Categories.Commands;

public sealed class UpdateCategoryHandler(IUnitOfWork uow, ICategoryRepository categoryRepository)
    : IRequestHandler<UpdateCategoryRequest, OperationResult>
{
    public async Task<OperationResult> Handle(UpdateCategoryRequest request, CancellationToken cancellationToken)
    {
        var entity = await categoryRepository.FindAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        entity.Update(request.Name.Trim(), request.ParentCategoryId);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult.Fail();

        return OperationResult.Success();
    }
}
