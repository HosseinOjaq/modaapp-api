using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.ShoppingItems.Commands;

public sealed class UpsertCartItemHandler(
    IUnitOfWork uow,
    IShoppingItemRepository repository,
    IProductVariantRepository variantRepository)
    : IRequestHandler<UpsertCartItemRequest, OperationResult<UpsertCartItemResponse>>
{
    public async Task<OperationResult<UpsertCartItemResponse>> Handle(UpsertCartItemRequest request, CancellationToken cancellationToken)
    {
        var existing = await repository.FindTrackedByUserAndVariantAsync(request.UserId, request.ProductVariantId, cancellationToken);

        if (request.Quantity <= 0)
        {
            if (existing is not null)
                repository.Delete(existing);

            var saveRemove = await uow.SaveChangesAsync(cancellationToken);
            if (!saveRemove.IsSuccess)
                return OperationResult<UpsertCartItemResponse>.Fail();

            return new UpsertCartItemResponse { Id = 0, Quantity = 0 };
        }

        var variantInfo = await variantRepository.GetAsNoTrackingWithProductAsync(request.ProductVariantId, cancellationToken);
        if (variantInfo is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        if (!variantInfo.Product.Active)
            return ErrorModel.Create("Inactive", ValidationMessages.ProductInactive);

        if (variantInfo.Count < request.Quantity)
            return ErrorModel.Create("Stock", ValidationMessages.InsufficientStock);

        if (existing is null)
        {
            var entity = ShoppingItem.Create(request.UserId, variantInfo.ProductId, request.ProductVariantId, request.Quantity);
            repository.Add(entity);

            var save = await uow.SaveChangesAsync(cancellationToken);
            if (!save.IsSuccess)
                return OperationResult<UpsertCartItemResponse>.Fail();

            return new UpsertCartItemResponse { Id = entity.Id, Quantity = entity.Quantity };
        }

        existing.SetQuantity(request.Quantity);

        var saveUpdate = await uow.SaveChangesAsync(cancellationToken);
        if (!saveUpdate.IsSuccess)
            return OperationResult<UpsertCartItemResponse>.Fail();

        return new UpsertCartItemResponse { Id = existing.Id, Quantity = existing.Quantity };
    }
}
