namespace ModaApp.Application.Features.PageVisits.Queries;

public sealed class GetAllPageVisitResponse
{
    public int Id { get; init; }
    public string? IPAddress { get; init; }
    public string? PageUrl { get; init; }
    public DateTime VisitDate { get; init; }
}
