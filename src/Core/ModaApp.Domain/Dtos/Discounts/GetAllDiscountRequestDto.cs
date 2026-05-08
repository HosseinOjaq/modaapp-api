using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Enums;

namespace ModaApp.Domain.Dtos.Discounts;

public record GetAllDiscountRequestDto
{
    public DiscountTargetType? TargetType { get; init; }
    public int? ProductId { get; init; }
    public int? UserId { get; init; }
    public int? CategoryId { get; init; }
    public int? ProductSizeId { get; init; }
    public int? ProductColorId { get; init; }
    public DiscountValueType? ValueType { get; init; }
    public bool? IsActive { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
