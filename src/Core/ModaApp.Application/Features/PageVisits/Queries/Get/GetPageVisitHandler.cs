using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.PageVisits.Queries;

public sealed class GetPageVisitHandler(IPageVisitRepository repository)
    : IRequestHandler<GetPageVisitRequest, OperationResult<GetPageVisitResponse?>>
{
    public async Task<OperationResult<GetPageVisitResponse?>> Handle(GetPageVisitRequest request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetAsNoTrackingAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        return new GetPageVisitResponse
        {
            Id = entity.Id,
            IPAddress = entity.IPAddress,
            PageUrl = entity.PageUrl,
            VisitDate = entity.VisitDate
        };
    }
}
