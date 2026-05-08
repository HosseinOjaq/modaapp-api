namespace ModaApp.Application.Features.Products.Commands;

public record CreateProductRequest : IRequest<OperationResult<CreateProductResponse>>
{
    public string Title { get; init; } = default!;
    public string Description { get; init; } = default!;
    public string ShippingTime { get; init; } = default!;
    public int CategoryId { get; init; }
    public int BrandId { get; init; }
    public bool Active { get; init; } = true;
}
