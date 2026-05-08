using ModaApp.Domain.Enums;

namespace ModaApp.Application.Features.Payments.Queries;

public record GetAllPaymentRequest : IRequest<OperationResult<PagedResult<GetAllPaymentResponse>>>
{
    public int? OrderId { get; init; }
    public PaymentStatus? Status { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
