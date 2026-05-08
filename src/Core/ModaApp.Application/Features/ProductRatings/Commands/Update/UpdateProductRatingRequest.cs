namespace ModaApp.Application.Features.ProductRatings.Commands;

public record UpdateProductRatingRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
    public int Rating { get; init; }
}
