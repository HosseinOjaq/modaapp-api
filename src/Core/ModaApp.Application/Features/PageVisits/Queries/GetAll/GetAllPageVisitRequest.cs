namespace ModaApp.Application.Features.PageVisits.Queries;

public record GetAllPageVisitRequest : IRequest<OperationResult<PagedResult<GetAllPageVisitResponse>>>
{
    public string? PageUrl { get; init; }
    public DateTime? FromDate { get; init; }
    public DateTime? ToDate { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
