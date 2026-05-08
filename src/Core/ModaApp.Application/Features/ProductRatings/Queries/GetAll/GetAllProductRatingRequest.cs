namespace ModaApp.Application.Features.ProductRatings.Queries;

public record GetAllProductRatingRequest : IRequest<OperationResult<PagedResult<GetAllProductRatingResponse>>>
{
    public int? ProductId { get; init; }
    public int? UserId { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
