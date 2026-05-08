namespace ModaApp.Application.Features.ProductFiles.Queries;

public sealed class GetAllProductFileResponse
{
    public int Id { get; init; }
    public int ProductId { get; init; }
    public string FileName { get; init; } = default!;
    public bool MainPicture { get; init; }
}
