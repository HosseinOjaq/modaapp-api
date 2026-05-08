using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.Payments.Commands;

public sealed class CreatePaymentHandler(IUnitOfWork uow, IPaymentRepository repository)
    : IRequestHandler<CreatePaymentRequest, OperationResult<CreatePaymentResponse>>
{
    public async Task<OperationResult<CreatePaymentResponse>> Handle(CreatePaymentRequest request, CancellationToken cancellationToken)
    {
        var entity = Payment.Create(
            request.OrderId,
            request.Price,
            request.Status,
            request.StatusCode,
            request.RefrencID,
            request.Authority);
        repository.Add(entity);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult<CreatePaymentResponse>.Fail();

        return new CreatePaymentResponse { Id = entity.Id };
    }
}
