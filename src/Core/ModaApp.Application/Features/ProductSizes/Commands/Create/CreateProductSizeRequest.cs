namespace ModaApp.Application.Features.ProductSizes.Commands;

public record CreateProductSizeRequest : IRequest<OperationResult<CreateProductSizeResponse>>
{
    public string Title { get; init; } = default!;
}
