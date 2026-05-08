using ModaApp.Domain.Repositories;
using ModaApp.Application.Services.Interfaces;
using ModaApp.Application.Services.Models;

namespace ModaApp.Application.Features.Checkout.Queries;

public sealed class GetCartSummaryHandler(IShoppingItemRepository shoppingRepository, ICheckoutPricingService pricingService)
    : IRequestHandler<GetCartSummaryRequest, OperationResult<GetCartSummaryResponse>>
{
    public async Task<OperationResult<GetCartSummaryResponse>> Handle(GetCartSummaryRequest request, CancellationToken cancellationToken)
    {
        var items = await shoppingRepository.ListTrackedWithVariantsByUserIdAsync(request.UserId, cancellationToken);
        if (items.Count == 0)
        {
            return new GetCartSummaryResponse();
        }

        var lines = items.Select(i => new CheckoutCartLine(
            i.Id,
            i.ProductVariantId,
            i.ProductId,
            i.Product.CategoryId,
            i.ProductVariant.ProductSizeId,
            i.ProductVariant.ProductColorId,
            i.ProductVariant.Price,
            i.Quantity)).ToList();

        var snapshot = await pricingService.PriceCartAsync(request.UserId, lines, cancellationToken);

        var dtos = snapshot.Lines.Select(pl =>
        {
            var item = items.First(x => x.Id == pl.ShoppingItemId);
            return new CartLineSummaryDto
            {
                ShoppingItemId = pl.ShoppingItemId,
                ProductVariantId = pl.ProductVariantId,
                ProductId = pl.ProductId,
                ProductTitle = item.Product.Title,
                Quantity = pl.Quantity,
                UnitPrice = pl.UnitPrice,
                LineSubtotal = pl.LineSubtotal,
                LineDiscount = pl.LineDiscount,
                LineTotal = pl.LineTotal,
                UnitPriceAfterLineDiscount = pl.UnitPriceAfterLineDiscount
            };
        }).ToList();

        return new GetCartSummaryResponse
        {
            Lines = dtos,
            SubtotalBeforeDiscounts = snapshot.SubtotalBeforeDiscounts,
            TotalLineDiscounts = snapshot.TotalLineDiscounts,
            SubtotalAfterLineDiscounts = snapshot.SubtotalAfterLineDiscounts,
            UserLevelDiscount = snapshot.UserLevelDiscount,
            GrandTotal = snapshot.GrandTotal
        };
    }
}
