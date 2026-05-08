using MediatR;
using ModaApp.Application.Common.Messages;
using ModaApp.Application.Common.Contracts;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Orders.Commands;

public sealed class CancelOrderHandler(
    IUnitOfWork uow,
    IOrderRepository orderRepository,
    IOrderDetailRepository orderDetailRepository,
    IProductVariantRepository productVariantRepository,
    IPaymentRepository paymentRepository)
    : IRequestHandler<CancelOrderRequest, OperationResult>
{
    public async Task<OperationResult> Handle(CancelOrderRequest request, CancellationToken cancellationToken)
    {
        var order = await orderRepository.FindAsync(request.OrderId);
        if (order is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.OrderNotFound);

        if (order.IsCancelled)
            return ErrorModel.Create("AlreadyCancelled", ValidationMessages.OrderAlreadyCancelled);

        if (request.Kind == OrderCancellationKind.ByCustomer)
        {
            if (request.CustomerUserId != order.UserId)
                return ErrorModel.Create("Forbidden", ValidationMessages.OrderNotOwned);

            if (await paymentRepository.OrderHasCompletedPaymentAsync(order.Id, cancellationToken))
                return ErrorModel.Create("PaidOrder", ValidationMessages.OrderCannotCancelAfterPayment);
        }

        var lines = await orderDetailRepository.ListByOrderIdAsync(order.Id, cancellationToken);
        foreach (var line in lines)
        {
            if (line.ProductVariantId is not int variantId || variantId <= 0 || line.Count <= 0)
                return ErrorModel.Create("InvalidDetail", "ردیف سفارش بدون تنوع کالا قابل بازگردانی موجودی نیست.");

            var variant = await productVariantRepository.FindAsync(variantId);
            if (variant is null)
                return ErrorModel.Create("VariantMissing", ValidationMessages.InvalidId);

            variant.RestoreStock(line.Count);
        }

        order.MarkCancelled(request.Reason?.Trim());

        var save = await uow.SaveChangesAsync(cancellationToken);
        return !save.IsSuccess ? OperationResult.Fail() : OperationResult.Success();
    }
}
