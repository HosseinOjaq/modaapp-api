using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.Orders.Commands;

public sealed class DeleteOrderHandler(
    IUnitOfWork uow,
    IOrderRepository orderRepository,
    IPaymentRepository paymentRepository,
    IOrderDetailRepository orderDetailRepository)
    : IRequestHandler<DeleteOrderRequest, OperationResult>
{
    public async Task<OperationResult> Handle(DeleteOrderRequest request, CancellationToken cancellationToken)
    {
        var order = await orderRepository.FindAsync(request.Id);
        if (order is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.OrderNotFound);

        foreach (var payment in await paymentRepository.ListByOrderIdAsync(request.Id, cancellationToken))
            paymentRepository.Delete(payment);

        foreach (var detail in await orderDetailRepository.ListByOrderIdAsync(request.Id, cancellationToken))
            orderDetailRepository.Delete(detail);

        orderRepository.Delete(order);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult.Fail();

        return OperationResult.Success();
    }
}
