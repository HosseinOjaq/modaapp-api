namespace ModaApp.Application.Features.OrderDetails.Queries;

public sealed class GetAllOrderDetailResponse
{
    public int Id { get; init; }
    public int OrderId { get; init; }
    public int ProductId { get; init; }
    public int? ProductVariantId { get; init; }
    public int Count { get; init; }
    public decimal Price { get; init; }
}
