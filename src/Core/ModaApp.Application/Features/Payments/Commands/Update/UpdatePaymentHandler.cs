using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.Payments.Commands;

public sealed class UpdatePaymentHandler(IUnitOfWork uow, IPaymentRepository repository)
    : IRequestHandler<UpdatePaymentRequest, OperationResult>
{
    public async Task<OperationResult> Handle(UpdatePaymentRequest request, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.PaymentNotFound);

        entity.Update(request.Status, request.StatusCode, request.Authority);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult.Fail();

        return OperationResult.Success();
    }
}
