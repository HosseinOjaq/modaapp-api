using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Mappings.Contracts;

namespace ModaApp.Application.Features.Tags.Queries;

public sealed class GetAllTagHandler(ITagRepository tagRepository, ITagMapperService mapper)
    : IRequestHandler<GetAllTagRequest, OperationResult<PagedResult<GetAllTagResponse>>>
{
    public async Task<OperationResult<PagedResult<GetAllTagResponse>>> Handle(GetAllTagRequest request, CancellationToken cancellationToken)
    {
        var dto = mapper.Map(request);
        var tags = await tagRepository.GetAllAsync(dto);
        return mapper.Map(tags);
    }
}
