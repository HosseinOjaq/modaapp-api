using ModaApp.Domain.Dtos.Pagination;

namespace ModaApp.Application.Features.Products.Queries;

public record GetAllProductRequest : IRequest<OperationResult<PagedResult<GetAllProductResponse>>>
{
    public string? Title { get; init; }
    public int? CategoryId { get; init; }
    public int? BrandId { get; init; }
    public bool? Active { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
