using ModaApp.Domain.Dtos.OrderDetails;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.OrderDetails.Queries;

public sealed class GetAllOrderDetailHandler(IOrderDetailRepository repository)
    : IRequestHandler<GetAllOrderDetailRequest, OperationResult<PagedResult<GetAllOrderDetailResponse>>>
{
    public async Task<OperationResult<PagedResult<GetAllOrderDetailResponse>>> Handle(GetAllOrderDetailRequest request, CancellationToken cancellationToken)
    {
        var dto = new GetAllOrderDetailRequestDto
        {
            OrderId = request.OrderId,
            ProductId = request.ProductId,
            Pagination = request.Pagination
        };
        var page = await repository.GetAllAsync(dto);
        var items = page.Items.Select(x => new GetAllOrderDetailResponse
        {
            Id = x.Id,
            OrderId = x.OrderId,
            ProductId = x.ProductId,
            ProductVariantId = x.ProductVariantId,
            Count = x.Count,
            Price = x.Price
        }).ToList();

        return PagedResult<GetAllOrderDetailResponse>.Create(items, page);
    }
}
