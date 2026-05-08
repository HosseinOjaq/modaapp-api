using ModaApp.Domain.Enums;

namespace ModaApp.Application.Features.Discounts.Queries;

public record GetAllDiscountResponse
{
    public int Id { get; init; }
    public DiscountTargetType TargetType { get; init; }
    public int? ProductId { get; init; }
    public int? UserId { get; init; }
    public int? CategoryId { get; init; }
    public int? ProductSizeId { get; init; }
    public int? ProductColorId { get; init; }
    public string? TargetProductTitle { get; init; }
    public string? TargetUserName { get; init; }
    public string? TargetCategoryName { get; init; }
    public string? TargetProductSizeTitle { get; init; }
    public string? TargetProductColorTitle { get; init; }

    public DiscountValueType ValueType { get; init; }
    public decimal Value { get; init; }
    public decimal? MinDiscountAmount { get; init; }
    public decimal? MaxDiscountAmount { get; init; }
    public bool IsActive { get; init; }
}
