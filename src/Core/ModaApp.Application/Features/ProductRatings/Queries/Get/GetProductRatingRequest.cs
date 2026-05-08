namespace ModaApp.Application.Features.ProductRatings.Queries;

public record GetProductRatingRequest : IRequest<OperationResult<GetProductRatingResponse?>>
{
    public int Id { get; init; }
}
