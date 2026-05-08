namespace ModaApp.Application.Features.Discounts.Queries;

public record GetDiscountRequest : IRequest<OperationResult<GetDiscountResponse?>>
{
    public int Id { get; init; }
}
