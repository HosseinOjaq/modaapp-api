namespace ModaApp.Application.Features.Checkout.Commands;

public sealed class PlaceOrderFromCartResponse
{
    public int OrderId { get; init; }
    public int Code { get; init; }
    public decimal GrandTotal { get; init; }
}
