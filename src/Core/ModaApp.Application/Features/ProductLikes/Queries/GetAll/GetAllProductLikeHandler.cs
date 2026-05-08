using ModaApp.Domain.Dtos.ProductLikes;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.ProductLikes.Queries;

public sealed class GetAllProductLikeHandler(IProductLikeRepository repository)
    : IRequestHandler<GetAllProductLikeRequest, OperationResult<PagedResult<GetAllProductLikeResponse>>>
{
    public async Task<OperationResult<PagedResult<GetAllProductLikeResponse>>> Handle(GetAllProductLikeRequest request, CancellationToken cancellationToken)
    {
        var dto = new GetAllProductLikeRequestDto
        {
            ProductId = request.ProductId,
            UserId = request.UserId,
            Pagination = request.Pagination
        };
        var page = await repository.GetAllAsync(dto);
        var items = page.Items.Select(x => new GetAllProductLikeResponse
        {
            Id = x.Id,
            ProductId = x.ProductId,
            UserId = x.UserId
        }).ToList();

        return PagedResult<GetAllProductLikeResponse>.Create(items, page);
    }
}
