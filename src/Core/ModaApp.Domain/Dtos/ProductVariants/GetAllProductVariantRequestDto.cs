using ModaApp.Domain.Dtos.Pagination;

namespace ModaApp.Domain.Dtos.ProductVariants;

public record GetAllProductVariantRequestDto
{
    public int? ProductId { get; init; }
    public int? ProductSizeId { get; init; }
    public int? ProductColorId { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
