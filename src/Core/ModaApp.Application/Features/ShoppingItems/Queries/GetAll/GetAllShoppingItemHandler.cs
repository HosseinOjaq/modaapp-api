using ModaApp.Domain.Dtos.ShoppingItems;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.ShoppingItems.Queries;

public sealed class GetAllShoppingItemHandler(IShoppingItemRepository repository)
    : IRequestHandler<GetAllShoppingItemRequest, OperationResult<PagedResult<GetAllShoppingItemResponse>>>
{
    public async Task<OperationResult<PagedResult<GetAllShoppingItemResponse>>> Handle(GetAllShoppingItemRequest request, CancellationToken cancellationToken)
    {
        var dto = new GetAllShoppingItemRequestDto
        {
            UserId = request.UserId,
            ProductId = request.ProductId,
            Pagination = request.Pagination
        };
        var page = await repository.GetAllAsync(dto);
        var items = page.Items.Select(x => new GetAllShoppingItemResponse
        {
            Id = x.Id,
            UserId = x.UserId,
            ProductId = x.ProductId,
            ProductVariantId = x.ProductVariantId,
            Quantity = x.Quantity,
            Created_At = x.Created_At
        }).ToList();

        return PagedResult<GetAllShoppingItemResponse>.Create(items, page);
    }
}
