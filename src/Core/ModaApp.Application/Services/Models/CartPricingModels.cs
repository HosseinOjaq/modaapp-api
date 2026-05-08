namespace ModaApp.Application.Services.Models;

/// <summary>ورودی یک خط سبد برای محاسبهٔ قیمت و تخفیف.</summary>
public sealed record CheckoutCartLine(
    int ShoppingItemId,
    int ProductVariantId,
    int ProductId,
    int CategoryId,
    int SizeId,
    int ColorId,
    decimal UnitPrice,
    int Quantity);

public sealed record PricedCartLine(
    int ShoppingItemId,
    int ProductVariantId,
    int ProductId,
    int CategoryId,
    decimal UnitPrice,
    int Quantity,
    decimal LineSubtotal,
    decimal LineDiscount,
    decimal LineTotal,
    decimal UnitPriceAfterLineDiscount);

public sealed record CartPricingSnapshot(
    IReadOnlyList<PricedCartLine> Lines,
    decimal SubtotalBeforeDiscounts,
    decimal TotalLineDiscounts,
    decimal SubtotalAfterLineDiscounts,
    decimal UserLevelDiscount,
    decimal GrandTotal)
{
    public static CartPricingSnapshot Empty { get; } = new(
        Array.Empty<PricedCartLine>(),
        0, 0, 0, 0, 0);
}
