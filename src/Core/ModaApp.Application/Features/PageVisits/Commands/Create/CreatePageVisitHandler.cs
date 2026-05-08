using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.PageVisits.Commands;

public sealed class CreatePageVisitHandler(IUnitOfWork uow, IPageVisitRepository repository)
    : IRequestHandler<CreatePageVisitRequest, OperationResult<CreatePageVisitResponse>>
{
    public async Task<OperationResult<CreatePageVisitResponse>> Handle(CreatePageVisitRequest request, CancellationToken cancellationToken)
    {
        var entity = PageVisit.Create(request.IPAddress, request.PageUrl);
        repository.Add(entity);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult<CreatePageVisitResponse>.Fail();

        return new CreatePageVisitResponse { Id = entity.Id };
    }
}
