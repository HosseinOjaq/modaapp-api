using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;
using ModaApp.Application.Services.Interfaces;
using ModaApp.Application.Services.Models;

namespace ModaApp.Application.Features.Checkout.Commands;

public sealed class PlaceOrderFromCartHandler(
    IUnitOfWork uow,
    IShoppingItemRepository shoppingRepository,
    IOrderRepository orderRepository,
    IOrderDetailRepository orderDetailRepository,
    IProductVariantRepository variantRepository,
    ICheckoutPricingService pricingService)
    : IRequestHandler<PlaceOrderFromCartRequest, OperationResult<PlaceOrderFromCartResponse>>
{
    public async Task<OperationResult<PlaceOrderFromCartResponse>> Handle(PlaceOrderFromCartRequest request, CancellationToken cancellationToken)
    {
        var items = await shoppingRepository.ListTrackedWithVariantsByUserIdAsync(request.UserId, cancellationToken);
        if (items.Count == 0)
            return ErrorModel.Create("EmptyCart", ValidationMessages.EmptyCart);

        foreach (var i in items)
        {
            if (!i.Product.Active)
                return ErrorModel.Create("Inactive", ValidationMessages.ProductInactive);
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

        foreach (var pl in snapshot.Lines)
        {
            var variant = await variantRepository.FindAsync(pl.ProductVariantId);
            if (variant is null)
                return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

            if (variant.Count < pl.Quantity)
                return ErrorModel.Create("Stock", ValidationMessages.InsufficientStock);
        }

        var code = await orderRepository.ReserveNextOrderCodeAsync(cancellationToken);
        var order = Order.Create(request.UserId, snapshot.GrandTotal, request.IsFinaly, code);
        orderRepository.Add(order);

        var saveOrder = await uow.SaveChangesAsync(cancellationToken);
        if (!saveOrder.IsSuccess)
            return OperationResult<PlaceOrderFromCartResponse>.Fail();

        foreach (var pl in snapshot.Lines)
        {
            var detail = OrderDetail.Create(order.Id, pl.ProductId, pl.ProductVariantId, pl.Quantity, pl.UnitPriceAfterLineDiscount);
            orderDetailRepository.Add(detail);
        }

        foreach (var pl in snapshot.Lines)
        {
            var variant = await variantRepository.FindAsync(pl.ProductVariantId);
            if (variant is null || !variant.TryDecreaseStock(pl.Quantity))
            {
                return ErrorModel.Create("Stock", ValidationMessages.InsufficientStock);
            }
        }

        await shoppingRepository.ClearTrackedCartAsync(request.UserId, cancellationToken);

        var saveRest = await uow.SaveChangesAsync(cancellationToken);
        if (!saveRest.IsSuccess)
            return OperationResult<PlaceOrderFromCartResponse>.Fail();

        return new PlaceOrderFromCartResponse
        {
            OrderId = order.Id,
            Code = order.Code,
            GrandTotal = snapshot.GrandTotal
        };
    }
}
