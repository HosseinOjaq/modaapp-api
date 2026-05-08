namespace ModaApp.Application.Features.Products.Commands;

public record DeleteProductRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
}
