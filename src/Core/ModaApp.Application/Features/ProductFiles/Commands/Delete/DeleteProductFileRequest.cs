namespace ModaApp.Application.Features.ProductFiles.Commands;

public record DeleteProductFileRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
}
