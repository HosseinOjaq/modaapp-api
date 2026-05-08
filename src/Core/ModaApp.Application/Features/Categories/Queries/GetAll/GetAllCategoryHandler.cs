using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Mappings.Contracts;

namespace ModaApp.Application.Features.Categories.Queries;

public sealed class GetAllCategoryHandler(ICategoryRepository categoryRepository, ICategoryMapperService mapper)
    : IRequestHandler<GetAllCategoryRequest, OperationResult<PagedResult<GetAllCategoryResponse>>>
{
    public async Task<OperationResult<PagedResult<GetAllCategoryResponse>>> Handle(GetAllCategoryRequest request, CancellationToken cancellationToken)
    {
        var dto = mapper.Map(request);
        var page = await categoryRepository.GetAllAsync(dto);
        return mapper.Map(page);
    }
}
