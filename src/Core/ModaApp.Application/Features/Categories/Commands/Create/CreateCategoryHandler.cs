using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.Categories.Commands;

public sealed class CreateCategoryHandler(IUnitOfWork uow, ICategoryRepository categoryRepository)
    : IRequestHandler<CreateCategoryRequest, OperationResult<CreateCategoryResponse>>
{
    public async Task<OperationResult<CreateCategoryResponse>> Handle(CreateCategoryRequest request, CancellationToken cancellationToken)
    {
        var entity = Category.Create(request.Name.Trim(), request.ParentCategoryId);
        categoryRepository.Add(entity);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult<CreateCategoryResponse>.Fail();

        return new CreateCategoryResponse { Id = entity.Id };
    }
}
