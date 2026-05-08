namespace ModaApp.Application.Features.ProductRatings.Queries;

public sealed class GetProductRatingResponse
{
    public int Id { get; init; }
    public int ProductId { get; init; }
    public int UserId { get; init; }
    public int Rating { get; init; }
}
