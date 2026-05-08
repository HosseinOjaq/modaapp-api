namespace ModaApp.Application.Features.ProductSizes.Commands;

public record UpdateProductSizeRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
    public string Title { get; init; } = default!;
}
