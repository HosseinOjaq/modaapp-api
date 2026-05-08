namespace ModaApp.Application.Features.Payments.Commands;

public record DeletePaymentRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
}
