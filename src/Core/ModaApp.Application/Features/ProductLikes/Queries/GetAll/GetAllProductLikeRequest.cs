namespace ModaApp.Application.Features.ProductLikes.Queries;

public record GetAllProductLikeRequest : IRequest<OperationResult<PagedResult<GetAllProductLikeResponse>>>
{
    public int? ProductId { get; init; }
    public int? UserId { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
