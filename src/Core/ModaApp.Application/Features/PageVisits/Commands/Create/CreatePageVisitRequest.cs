namespace ModaApp.Application.Features.PageVisits.Commands;

public record CreatePageVisitRequest : IRequest<OperationResult<CreatePageVisitResponse>>
{
    public string? IPAddress { get; init; }
    public string? PageUrl { get; init; }
}
