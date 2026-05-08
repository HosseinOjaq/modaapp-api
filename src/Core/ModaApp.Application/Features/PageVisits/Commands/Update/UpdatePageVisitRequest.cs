namespace ModaApp.Application.Features.PageVisits.Commands;

public record UpdatePageVisitRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
    public string? IPAddress { get; init; }
    public string? PageUrl { get; init; }
}
