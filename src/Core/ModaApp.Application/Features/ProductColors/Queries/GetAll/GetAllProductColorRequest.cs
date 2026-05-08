using ModaApp.Domain.Dtos.Pagination;

namespace ModaApp.Application.Features.ProductColors.Queries;

public record GetAllProductColorRequest : IRequest<OperationResult<PagedResult<GetAllProductColorResponse>>>
{
    public string? Title { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
