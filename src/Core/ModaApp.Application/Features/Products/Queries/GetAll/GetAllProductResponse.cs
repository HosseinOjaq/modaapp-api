namespace ModaApp.Application.Features.Products.Queries;

public record GetAllProductResponse
{
    public int Id { get; init; }
    public string Title { get; init; } = default!;
    public string Description { get; init; } = default!;
    public string ShippingTime { get; init; } = default!;
    public int CategoryId { get; init; }
    public int BrandId { get; init; }
    public bool Active { get; init; }
}
