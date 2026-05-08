using ModaApp.Domain.Dtos.Pagination;

namespace ModaApp.Domain.Dtos.Orders;

public record GetAllOrderRequestDto
{
    public int? UserId { get; init; }
    public bool? IsFinaly { get; init; }
    public int? Code { get; init; }
    public bool? IsCancelled { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
