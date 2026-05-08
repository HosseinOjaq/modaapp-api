namespace ModaApp.Application.Features.ProductFiles.Commands;

public record UpdateProductFileRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
    public string FileName { get; init; } = default!;
    public bool MainPicture { get; init; }
}
