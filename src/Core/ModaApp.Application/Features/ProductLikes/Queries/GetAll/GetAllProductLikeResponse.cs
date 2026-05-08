namespace ModaApp.Application.Features.ProductLikes.Queries;

public sealed class GetAllProductLikeResponse
{
    public int Id { get; init; }
    public int ProductId { get; init; }
    public int UserId { get; init; }
}
