using ModaApp.Domain.Entities;
using ModaApp.Domain.Enums;

namespace ModaApp.Domain.Discounts;

/// <summary>
/// محاسبهٔ مبلغ تخفیف از روی مبلغ پایه و اعمال کف/سقف اختیاری.
/// </summary>
public static class DiscountAmountCalculator
{
    public static decimal ComputeRawDiscount(decimal amountBeforeDiscount, DiscountValueType valueType, decimal value)
    {
        return valueType switch
        {
            DiscountValueType.Percent =>
                Math.Round(amountBeforeDiscount * value / 100m, 2, MidpointRounding.AwayFromZero),
            DiscountValueType.FixedAmount =>
                Math.Round(value, 2, MidpointRounding.AwayFromZero),
            _ => throw new ArgumentOutOfRangeException(nameof(valueType), valueType, null)
        };
    }

    /// <summary>
    /// محدود کردن مبلغ محاسبه‌شده بین حداقل و حداکثر (هر کدام null یعنی بدون آن مرز).
    /// </summary>
    public static decimal ApplyMinMax(decimal computedDiscount, decimal? minDiscountAmount, decimal? maxDiscountAmount)
    {
        var min = minDiscountAmount ?? 0m;
        var max = maxDiscountAmount ?? decimal.MaxValue;
        if (max < min)
            max = min;

        if (computedDiscount < min)
            return min;
        if (computedDiscount > max)
            return max;
        return computedDiscount;
    }

    public static decimal ComputeAppliedDiscount(decimal amountBeforeDiscount, Discount discount)
    {
        if (!discount.IsActive)
            return 0m;

        var raw = ComputeRawDiscount(amountBeforeDiscount, discount.ValueType, discount.Value);
        return ApplyMinMax(raw, discount.MinDiscountAmount, discount.MaxDiscountAmount);
    }

    /// <summary>
    /// برای تخفیف‌های هدف=محصول؛ اگر سایز/رنگ با خط فروش هم‌خوان نباشد صفر برمی‌گردد.
    /// </summary>
    public static decimal ComputeAppliedDiscountForProductVariant(
        decimal amountBeforeDiscount,
        Discount discount,
        int productId,
        int variantProductSizeId,
        int variantProductColorId)
    {
        if (!discount.AppliesToProductVariant(productId, variantProductSizeId, variantProductColorId))
            return 0m;

        return ComputeAppliedDiscount(amountBeforeDiscount, discount);
    }
}
