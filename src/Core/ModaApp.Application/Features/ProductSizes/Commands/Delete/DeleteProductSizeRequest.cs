namespace ModaApp.Application.Features.ProductSizes.Commands;

public record DeleteProductSizeRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
}
