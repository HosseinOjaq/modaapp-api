namespace ModaApp.Application.Features.ProductSizes.Queries;

public record GetProductSizeRequest : IRequest<OperationResult<GetProductSizeResponse?>>
{
    public int Id { get; init; }
}
