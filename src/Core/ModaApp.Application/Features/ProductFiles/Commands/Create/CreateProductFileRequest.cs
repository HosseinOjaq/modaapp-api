namespace ModaApp.Application.Features.ProductFiles.Commands;

public record CreateProductFileRequest : IRequest<OperationResult<CreateProductFileResponse>>
{
    public int ProductId { get; init; }
    public string FileName { get; init; } = default!;
    public bool MainPicture { get; init; }
}
