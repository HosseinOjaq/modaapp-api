using ModaApp.Domain.Dtos.Pagination;

namespace ModaApp.Application.Features.Tags.Queries;

public record GetAllTagRequest : IRequest<OperationResult<PagedResult<GetAllTagResponse>>>
{
    public string? Title { get; init; }
    public bool? IsActive { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
