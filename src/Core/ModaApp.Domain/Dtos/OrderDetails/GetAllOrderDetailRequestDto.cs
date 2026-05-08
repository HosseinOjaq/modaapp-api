using ModaApp.Domain.Dtos.Pagination;

namespace ModaApp.Domain.Dtos.OrderDetails;

public record GetAllOrderDetailRequestDto
{
    public int? OrderId { get; init; }
    public int? ProductId { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
