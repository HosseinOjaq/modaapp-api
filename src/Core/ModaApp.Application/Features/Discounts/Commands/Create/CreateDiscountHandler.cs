using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.Discounts.Commands;

public sealed class CreateDiscountHandler(IUnitOfWork uow, IDiscountRepository discountRepository)
    : IRequestHandler<CreateDiscountRequest, OperationResult<CreateDiscountResponse>>
{
    public async Task<OperationResult<CreateDiscountResponse>> Handle(CreateDiscountRequest request, CancellationToken cancellationToken)
    {
        var entity = Discount.Create(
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

        discountRepository.Add(entity);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult<CreateDiscountResponse>.Fail();

        return new CreateDiscountResponse { Id = entity.Id };
    }
}
