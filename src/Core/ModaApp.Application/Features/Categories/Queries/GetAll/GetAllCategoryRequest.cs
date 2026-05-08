using ModaApp.Domain.Dtos.Pagination;

namespace ModaApp.Application.Features.Categories.Queries;

public record GetAllCategoryRequest : IRequest<OperationResult<PagedResult<GetAllCategoryResponse>>>
{
    public string? Name { get; init; }
    public int? ParentCategoryId { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
