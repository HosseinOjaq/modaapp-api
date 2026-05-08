namespace ModaApp.Application.Features.Products.Queries;

public record GetProductRequest : IRequest<OperationResult<GetProductResponse?>>
{
    public int Id { get; init; }
}
