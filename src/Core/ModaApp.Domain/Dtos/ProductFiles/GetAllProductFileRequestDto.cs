using ModaApp.Domain.Dtos.Pagination;

namespace ModaApp.Domain.Dtos.ProductFiles;

public record GetAllProductFileRequestDto
{
    public int? ProductId { get; init; }
    public string? FileName { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
