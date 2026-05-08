using ModaApp.Domain.Entities;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.ProductSizes;
using ModaApp.Application.Features.ProductSizes.Queries;
using ModaApp.Application.Mappings.Contracts;

namespace ModaApp.Application.Mappings;

public sealed class ProductSizeMapperService : IProductSizeMapperService
{
    public GetAllProductSizeRequestDto Map(GetAllProductSizeRequest model)
        => new()
        {
            Title = model.Title,
            Pagination = model.Pagination
        };

    public GetProductSizeResponse Map(ProductSize model)
        => new()
        {
            Id = model.Id,
            Title = model.Title
        };

    public PagedResult<GetAllProductSizeResponse> Map(PagedResult<ProductSize> model)
    {
        var items = model.Items
            .Select(x => new GetAllProductSizeResponse { Id = x.Id, Title = x.Title })
            .ToList();

        return PagedResult<GetAllProductSizeResponse>.Create(items, model);
    }
}
