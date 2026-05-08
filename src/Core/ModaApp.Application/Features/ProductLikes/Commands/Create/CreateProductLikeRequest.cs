namespace ModaApp.Application.Features.ProductLikes.Commands;

public record CreateProductLikeRequest : IRequest<OperationResult<CreateProductLikeResponse>>
{
    public int ProductId { get; init; }
    public int UserId { get; init; }
}
