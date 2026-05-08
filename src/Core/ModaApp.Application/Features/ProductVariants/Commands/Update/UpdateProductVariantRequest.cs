namespace ModaApp.Application.Features.ProductVariants.Commands;

public record UpdateProductVariantRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
    public int ProductSizeId { get; init; }
    public int ProductColorId { get; init; }
    public decimal Price { get; init; }
    public int Count { get; init; }
}
