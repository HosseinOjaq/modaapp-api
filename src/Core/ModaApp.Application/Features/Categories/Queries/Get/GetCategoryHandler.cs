using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Mappings.Contracts;

namespace ModaApp.Application.Features.Categories.Queries;

public sealed class GetCategoryHandler(ICategoryRepository categoryRepository, ICategoryMapperService mapper)
    : IRequestHandler<GetCategoryRequest, OperationResult<GetCategoryResponse?>>
{
    public async Task<OperationResult<GetCategoryResponse?>> Handle(GetCategoryRequest request, CancellationToken cancellationToken)
    {
        var entity = await categoryRepository.GetAsNoTrackingAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        return mapper.Map(entity);
    }
}
