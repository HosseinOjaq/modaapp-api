namespace ModaApp.Application.Features.ProductLikes.Commands;

public record DeleteProductLikeRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
}
