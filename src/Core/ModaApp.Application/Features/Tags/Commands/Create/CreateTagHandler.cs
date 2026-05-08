using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.Tags.Commands;

public sealed class CreateTagHandler(IUnitOfWork uow, ITagRepository tagRepository)
    : IRequestHandler<CreateTagRequest, OperationResult<CreateTagResponse>>
{
    public async Task<OperationResult<CreateTagResponse>> Handle(CreateTagRequest request, CancellationToken cancellationToken)
    {
        var tag = Tag.Create(request.Title.Trim());
        tagRepository.Add(tag);

        var saveChangesResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveChangesResult.IsSuccess)
            return OperationResult<CreateTagResponse>.Fail();

        return new CreateTagResponse { Id = tag.Id };
    }
}
