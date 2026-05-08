using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.Tags.Commands;

public sealed class UpdateTagHandler(IUnitOfWork uow, ITagRepository tagRepository)
    : IRequestHandler<UpdateTagRequest, OperationResult>
{
    public async Task<OperationResult> Handle(UpdateTagRequest request, CancellationToken cancellationToken)
    {
        var tag = await tagRepository.FindAsync(request.Id);
        if (tag is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        tag.Update(request.Title.Trim(), request.IsActive);

        var saveChangesResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveChangesResult.IsSuccess)
            return OperationResult.Fail();

        return OperationResult.Success();
    }
}
