namespace ModaApp.Application.Features.Checkout.Queries;

public sealed class GetCartSummaryResponse
{
    public List<CartLineSummaryDto> Lines { get; init; } = [];
    public decimal SubtotalBeforeDiscounts { get; init; }
    public decimal TotalLineDiscounts { get; init; }
    public decimal SubtotalAfterLineDiscounts { get; init; }
    public decimal UserLevelDiscount { get; init; }
    public decimal GrandTotal { get; init; }
}

public sealed class CartLineSummaryDto
{
    public int ShoppingItemId { get; init; }
    public int ProductVariantId { get; init; }
    public int ProductId { get; init; }
    public string ProductTitle { get; init; } = default!;
    public int Quantity { get; init; }
    public decimal UnitPrice { get; init; }
    public decimal LineSubtotal { get; init; }
    public decimal LineDiscount { get; init; }
    public decimal LineTotal { get; init; }
    public decimal UnitPriceAfterLineDiscount { get; init; }
}
