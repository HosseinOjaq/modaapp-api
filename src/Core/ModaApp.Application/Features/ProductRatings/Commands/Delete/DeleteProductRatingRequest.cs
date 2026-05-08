namespace ModaApp.Application.Features.ProductRatings.Commands;

public record DeleteProductRatingRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
}
