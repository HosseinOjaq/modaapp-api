using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.Discounts.Commands;

public sealed class DeleteDiscountHandler(IUnitOfWork uow, IDiscountRepository discountRepository)
    : IRequestHandler<DeleteDiscountRequest, OperationResult>
{
    public async Task<OperationResult> Handle(DeleteDiscountRequest request, CancellationToken cancellationToken)
    {
        var entity = await discountRepository.FindAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        discountRepository.Delete(entity);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult.Fail();

        return OperationResult.Success();
    }
}
