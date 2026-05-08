using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Enums;

namespace ModaApp.Domain.Dtos.Payments;

public record GetAllPaymentRequestDto
{
    public int? OrderId { get; init; }
    public PaymentStatus? Status { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
