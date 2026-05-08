using ModaApp.Domain.Enums;

namespace ModaApp.Application.Features.Payments.Commands;

public record UpdatePaymentRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
    public PaymentStatus Status { get; init; }
    public int StatusCode { get; init; }
    public string? Authority { get; init; }
}
