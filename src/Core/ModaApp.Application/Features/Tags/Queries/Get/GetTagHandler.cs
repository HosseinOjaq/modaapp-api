using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Mappings.Contracts;

namespace ModaApp.Application.Features.Tags.Queries;

public sealed class GetTagHandler(ITagRepository tagRepository, ITagMapperService mapper)
    : IRequestHandler<GetTagRequest, OperationResult<GetTagResponse?>>
{
    public async Task<OperationResult<GetTagResponse?>> Handle(GetTagRequest request, CancellationToken cancellationToken)
    {
        var tag = await tagRepository.GetAsNoTrackingAsync(request.Id);
        if (tag is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        return mapper.Map(tag);
    }
}
