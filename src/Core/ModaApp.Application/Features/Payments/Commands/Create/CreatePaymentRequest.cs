using ModaApp.Domain.Enums;

namespace ModaApp.Application.Features.Payments.Commands;

public record CreatePaymentRequest : IRequest<OperationResult<CreatePaymentResponse>>
{
    public int OrderId { get; init; }
    public decimal Price { get; init; }
    public PaymentStatus Status { get; init; }
    public int StatusCode { get; init; }
    public long RefrencID { get; init; }
    public string? Authority { get; init; }
}
