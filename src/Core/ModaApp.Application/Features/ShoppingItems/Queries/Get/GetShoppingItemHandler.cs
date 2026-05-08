using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.ShoppingItems.Queries;

public sealed class GetShoppingItemHandler(IShoppingItemRepository repository)
    : IRequestHandler<GetShoppingItemRequest, OperationResult<GetShoppingItemResponse?>>
{
    public async Task<OperationResult<GetShoppingItemResponse?>> Handle(GetShoppingItemRequest request, CancellationToken cancellationToken)
    {
        var entity = await repository.GetAsNoTrackingAsync(request.Id);
        if (entity is null)
            return ErrorModel.Create("InvalidId", ValidationMessages.InvalidId);

        return new GetShoppingItemResponse
        {
            Id = entity.Id,
            UserId = entity.UserId,
            ProductId = entity.ProductId,
            ProductVariantId = entity.ProductVariantId,
            Quantity = entity.Quantity,
            Created_At = entity.Created_At
        };
    }
}
