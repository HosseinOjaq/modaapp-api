using ModaApp.Domain.Enums;

namespace ModaApp.Application.Features.Discounts.Commands;

public record CreateDiscountRequest : IRequest<OperationResult<CreateDiscountResponse>>
{
    public DiscountTargetType TargetType { get; init; }
    public int? ProductId { get; init; }
    public int? UserId { get; init; }
    public int? CategoryId { get; init; }

    /// <summary>فقط برای تخفیف محصول؛ محدود کردن به سایز (اختیاری).</summary>
    public int? ProductSizeId { get; init; }
    /// <summary>فقط برای تخفیف محصول؛ محدود کردن به رنگ (اختیاری).</summary>
    public int? ProductColorId { get; init; }

    public DiscountValueType ValueType { get; init; }
    public decimal Value { get; init; }

    public decimal? MinDiscountAmount { get; init; }
    public decimal? MaxDiscountAmount { get; init; }

    public bool IsActive { get; init; } = true;
}
