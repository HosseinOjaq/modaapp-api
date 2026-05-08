namespace ModaApp.Application.Features.ProductSizes.Queries;

public record GetProductSizeResponse
{
    public int Id { get; init; }
    public string Title { get; init; } = default!;
}
