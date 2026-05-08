namespace ModaApp.Application.Features.ProductVariants.Queries;

public record GetAllProductVariantRequest : IRequest<OperationResult<PagedResult<GetAllProductVariantResponse>>>
{
    public int? ProductId { get; init; }
    public int? ProductSizeId { get; init; }
    public int? ProductColorId { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
