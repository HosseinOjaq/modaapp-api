namespace ModaApp.Application.Features.ProductFiles.Queries;

public record GetAllProductFileRequest : IRequest<OperationResult<PagedResult<GetAllProductFileResponse>>>
{
    public int? ProductId { get; init; }
    public string? FileName { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
