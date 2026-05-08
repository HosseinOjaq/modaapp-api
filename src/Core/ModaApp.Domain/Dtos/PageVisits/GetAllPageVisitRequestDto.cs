using ModaApp.Domain.Dtos.Pagination;

namespace ModaApp.Domain.Dtos.PageVisits;

public record GetAllPageVisitRequestDto
{
    public string? PageUrl { get; init; }
    public DateTime? FromDate { get; init; }
    public DateTime? ToDate { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
