namespace ModaApp.Application.Features.ShoppingItems.Commands;

public sealed class UpsertCartItemResponse
{
    public int Id { get; init; }
    public int Quantity { get; init; }
}
