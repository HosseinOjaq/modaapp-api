namespace ModaApp.Application.Features.ProductLikes.Queries;

public record GetProductLikeRequest : IRequest<OperationResult<GetProductLikeResponse?>>
{
    public int Id { get; init; }
}
