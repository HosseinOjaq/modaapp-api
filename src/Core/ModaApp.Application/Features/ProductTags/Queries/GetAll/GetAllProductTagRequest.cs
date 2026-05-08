namespace ModaApp.Application.Features.ProductTags.Queries;

public record GetAllProductTagRequest : IRequest<OperationResult<PagedResult<GetAllProductTagResponse>>>
{
    public int? ProductId { get; init; }
    public int? TagId { get; init; }
    public PagedRequest Pagination { get; init; } = new();
}
