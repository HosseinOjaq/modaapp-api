namespace ModaApp.Application.Features.PageVisits.Queries;

public sealed class GetPageVisitResponse
{
    public int Id { get; init; }
    public string? IPAddress { get; init; }
    public string? PageUrl { get; init; }
    public DateTime VisitDate { get; init; }
}
