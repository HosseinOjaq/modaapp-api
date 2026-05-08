namespace ModaApp.Application.Features.ProductTags.Queries;

public sealed class GetProductTagResponse
{
    public int Id { get; init; }
    public int ProductId { get; init; }
    public int TagId { get; init; }
}
