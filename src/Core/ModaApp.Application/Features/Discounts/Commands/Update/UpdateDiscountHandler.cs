using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.Discounts.Commands;

public sealed class UpdateDiscountHandler(IUnitOfWork uow, IDiscountRepository discountRepository)
    : IRequestHandler<UpdateDiscountRequest, OperationResult>
{
    public async Task<OperationResult> Handle(UpdateDiscountRequest request, CancellationToken cancellationToken)
    {
        var entity = await discountRepository.FindAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        entity.Update(
            request.TargetType,
            request.ProductId,
            request.UserId,
            request.CategoryId,
            request.ProductSizeId,
            request.ProductColorId,
            request.ValueType,
            request.Value,
            request.MinDiscountAmount,
            request.MaxDiscountAmount,
            request.IsActive);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult.Fail();

        return OperationResult.Success();
    }
}
