namespace ModaApp.Application.Features.Checkout.Queries;

public record GetCartSummaryRequest : IRequest<OperationResult<GetCartSummaryResponse>>
{
    public int UserId { get; init; }
}
