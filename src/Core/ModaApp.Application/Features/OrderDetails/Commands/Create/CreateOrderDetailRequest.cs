namespace ModaApp.Application.Features.OrderDetails.Commands;

public record CreateOrderDetailRequest : IRequest<OperationResult<CreateOrderDetailResponse>>
{
    public int OrderId { get; init; }
    public int ProductId { get; init; }
    public int? ProductVariantId { get; init; }
    public int Count { get; init; }
    public decimal Price { get; init; }
}
