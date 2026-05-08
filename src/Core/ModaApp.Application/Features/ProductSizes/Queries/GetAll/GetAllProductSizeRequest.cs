using ModaApp.Domain.Dtos.Pagination;

namespace ModaApp.Application.Features.ProductSizes.Queries;

public record GetAllProductSizeRequest : IRequest<OperationResult<PagedResult<GetAllProductSizeResponse>>>
{
    public string? Title { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
