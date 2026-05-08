using ModaApp.Domain.Enums;

namespace ModaApp.Application.Features.Payments.Queries;

public sealed class GetAllPaymentResponse
{
    public int Id { get; init; }
    public string? Authority { get; init; }
    public int OrderId { get; init; }
    public DateTime Date { get; init; }
    public int StatusCode { get; init; }
    public PaymentStatus Status { get; init; }
    public long RefrencID { get; init; }
    public decimal Price { get; init; }
}
