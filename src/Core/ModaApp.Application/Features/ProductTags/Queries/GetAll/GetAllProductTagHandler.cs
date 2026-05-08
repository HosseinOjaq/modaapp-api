using ModaApp.Domain.Dtos.ProductTags;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.ProductTags.Queries;

public sealed class GetAllProductTagHandler(IProductTagRepository repository)
    : IRequestHandler<GetAllProductTagRequest, OperationResult<PagedResult<GetAllProductTagResponse>>>
{
    public async Task<OperationResult<PagedResult<GetAllProductTagResponse>>> Handle(GetAllProductTagRequest request, CancellationToken cancellationToken)
    {
        var dto = new GetAllProductTagRequestDto
        {
            ProductId = request.ProductId,
            TagId = request.TagId,
            Pagination = request.Pagination
        };
        var page = await repository.GetAllAsync(dto);
        var items = page.Items.Select(x => new GetAllProductTagResponse
        {
            Id = x.Id,
            ProductId = x.ProductId,
            TagId = x.TagId
        }).ToList();

        return PagedResult<GetAllProductTagResponse>.Create(items, page);
    }
}
