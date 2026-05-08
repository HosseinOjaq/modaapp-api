namespace ModaApp.Application.Features.Payments.Queries;

public record GetPaymentRequest : IRequest<OperationResult<GetPaymentResponse?>>
{
    public int Id { get; init; }
}
