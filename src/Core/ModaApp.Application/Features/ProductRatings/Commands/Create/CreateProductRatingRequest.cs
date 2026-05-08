namespace ModaApp.Application.Features.ProductRatings.Commands;

public record CreateProductRatingRequest : IRequest<OperationResult<CreateProductRatingResponse>>
{
    public int ProductId { get; init; }
    public int UserId { get; init; }
    public int Rating { get; init; }
}
