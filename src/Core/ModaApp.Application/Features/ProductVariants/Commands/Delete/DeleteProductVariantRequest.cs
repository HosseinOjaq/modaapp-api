namespace ModaApp.Application.Features.ProductVariants.Commands;

public record DeleteProductVariantRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
}
