using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.Payments.Commands;

public sealed class DeletePaymentHandler(IUnitOfWork uow, IPaymentRepository repository)
    : IRequestHandler<DeletePaymentRequest, OperationResult>
{
    public async Task<OperationResult> Handle(DeletePaymentRequest request, CancellationToken cancellationToken)
    {
        var entity = await repository.FindAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.PaymentNotFound);

        repository.Delete(entity);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult.Fail();

        return OperationResult.Success();
    }
}
