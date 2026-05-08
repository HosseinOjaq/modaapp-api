using ModaApp.Domain.Dtos.Pagination;

namespace ModaApp.Application.Features.Brands.Queries;

public record GetAllBrandRequest : IRequest<OperationResult<PagedResult<GetAllBrandResponse>>>
{
    public string? Title { get; init; }
    public int? CategoryId { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
