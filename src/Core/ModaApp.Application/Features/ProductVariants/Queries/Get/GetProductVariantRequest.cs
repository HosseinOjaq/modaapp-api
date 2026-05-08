namespace ModaApp.Application.Features.ProductVariants.Queries;

public record GetProductVariantRequest : IRequest<OperationResult<GetProductVariantResponse?>>
{
    public int Id { get; init; }
}
