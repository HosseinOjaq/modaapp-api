using ModaApp.Domain.Discounts;
using ModaApp.Domain.Enums;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Services.Interfaces;
using ModaApp.Application.Services.Models;

namespace ModaApp.Application.Services.Implementations;

public sealed class CheckoutPricingService(IDiscountRepository discountRepository) : ICheckoutPricingService
{
    public async Task<CartPricingSnapshot> PriceCartAsync(int userId, IReadOnlyList<CheckoutCartLine> lines, CancellationToken cancellationToken = default)
    {
        if (lines.Count == 0)
            return CartPricingSnapshot.Empty;

        var productIds = lines.Select(l => l.ProductId).ToList();
        var categoryIds = lines.Select(l => l.CategoryId).Distinct().ToList();

        var allDiscounts = await discountRepository.GetActiveForCartAsync(userId, productIds, categoryIds, cancellationToken);

        var productDiscounts = allDiscounts.Where(d => d.TargetType == DiscountTargetType.Product).ToList();
        var categoryDiscounts = allDiscounts.Where(d => d.TargetType == DiscountTargetType.Category).ToList();
        var userDiscounts = allDiscounts.Where(d => d.TargetType == DiscountTargetType.User).ToList();

        decimal subtotalBefore = 0;
        decimal totalLineDisc = 0;
        var pricedLines = new List<PricedCartLine>();

        foreach (var line in lines)
        {
            var lineSubtotal = line.UnitPrice * line.Quantity;
            subtotalBefore += lineSubtotal;

            decimal bestLineDiscount = 0;

            foreach (var d in productDiscounts.Where(d => d.ProductId == line.ProductId))
            {
                var amt = DiscountAmountCalculator.ComputeAppliedDiscountForProductVariant(
                    lineSubtotal, d, line.ProductId, line.SizeId, line.ColorId);
                if (amt > bestLineDiscount)
                    bestLineDiscount = amt;
            }

            foreach (var d in categoryDiscounts.Where(d => d.CategoryId == line.CategoryId))
            {
                var amt = DiscountAmountCalculator.ComputeAppliedDiscount(lineSubtotal, d);
                if (amt > bestLineDiscount)
                    bestLineDiscount = amt;
            }

            bestLineDiscount = Math.Min(bestLineDiscount, lineSubtotal);
            totalLineDisc += bestLineDiscount;

            var lineTotal = lineSubtotal - bestLineDiscount;
            var unitAfter = line.Quantity > 0
                ? Math.Round(lineTotal / line.Quantity, 2, MidpointRounding.AwayFromZero)
                : 0m;

            pricedLines.Add(new PricedCartLine(
                line.ShoppingItemId,
                line.ProductVariantId,
                line.ProductId,
                line.CategoryId,
                line.UnitPrice,
                line.Quantity,
                lineSubtotal,
                bestLineDiscount,
                lineTotal,
                unitAfter));
        }

        var afterLines = subtotalBefore - totalLineDisc;

        decimal bestUserDisc = 0;
        foreach (var d in userDiscounts)
        {
            var amt = DiscountAmountCalculator.ComputeAppliedDiscount(afterLines, d);
            if (amt > bestUserDisc)
                bestUserDisc = amt;
        }

        bestUserDisc = Math.Min(bestUserDisc, afterLines);
        var grand = afterLines - bestUserDisc;

        return new CartPricingSnapshot(
            pricedLines,
            subtotalBefore,
            totalLineDisc,
            afterLines,
            bestUserDisc,
            grand);
    }
}
