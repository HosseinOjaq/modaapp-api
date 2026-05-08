namespace ModaApp.Application.Features.ShoppingItems.Queries;

public sealed class GetAllShoppingItemResponse
{
    public int Id { get; init; }
    public int UserId { get; init; }
    public int ProductId { get; init; }
    public int ProductVariantId { get; init; }
    public int Quantity { get; init; }
    public DateTime Created_At { get; init; }
}
