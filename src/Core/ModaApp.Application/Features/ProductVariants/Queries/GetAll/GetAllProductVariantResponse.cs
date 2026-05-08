namespace ModaApp.Application.Features.ProductVariants.Queries;

public record GetAllProductVariantResponse
{
    public int Id { get; init; }
    public int ProductId { get; init; }
    public int ProductSizeId { get; init; }
    public string ProductSizeTitle { get; init; } = default!;
    public int ProductColorId { get; init; }
    public string ProductColorTitle { get; init; } = default!;
    public decimal Price { get; init; }
    public int Count { get; init; }
}
