namespace ModaApp.Application.Features.PageVisits.Queries;

public record GetPageVisitRequest : IRequest<OperationResult<GetPageVisitResponse?>>
{
    public int Id { get; init; }
}
