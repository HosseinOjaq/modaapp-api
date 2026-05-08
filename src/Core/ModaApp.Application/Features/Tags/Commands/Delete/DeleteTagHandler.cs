using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.Tags.Commands;

public sealed class DeleteTagHandler(IUnitOfWork uow, ITagRepository tagRepository)
    : IRequestHandler<DeleteTagRequest, OperationResult>
{
    public async Task<OperationResult> Handle(DeleteTagRequest request, CancellationToken cancellationToken)
    {
        var tag = await tagRepository.FindAsync(request.Id);
        if (tag is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        if (await tagRepository.IsLinkedToProductsAsync(request.Id, cancellationToken))
            return ErrorModel.Create("InUse", ValidationMessages.TagInUse);

        tagRepository.Delete(tag);

        var saveChangesResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveChangesResult.IsSuccess)
            return OperationResult.Fail();

        return OperationResult.Success();
    }
}
