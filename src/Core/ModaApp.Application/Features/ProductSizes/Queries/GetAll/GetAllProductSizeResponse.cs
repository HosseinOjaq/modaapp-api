namespace ModaApp.Application.Features.ProductSizes.Queries;

public record GetAllProductSizeResponse
{
    public int Id { get; init; }
    public string Title { get; init; } = default!;
}
