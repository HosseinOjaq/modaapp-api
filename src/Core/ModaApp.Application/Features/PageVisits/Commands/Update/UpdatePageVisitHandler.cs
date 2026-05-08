using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.PageVisits.Commands;

public sealed class UpdatePageVisitHandler(IUnitOfWork uow, IPageVisitRepository repository)
    : IRequestHandler<UpdatePageVisitRequest, OperationResult>
{
    public async Task<OperationResult> Handle(UpdatePageVisitRequest request, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        entity.Update(request.IPAddress, request.PageUrl);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult.Fail();

        return OperationResult.Success();
    }
}
