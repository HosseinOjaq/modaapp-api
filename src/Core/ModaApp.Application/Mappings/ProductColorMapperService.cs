using ModaApp.Domain.Entities;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.ProductColors;
using ModaApp.Application.Features.ProductColors.Queries;
using ModaApp.Application.Mappings.Contracts;

namespace ModaApp.Application.Mappings;

public sealed class ProductColorMapperService : IProductColorMapperService
{
    public GetAllProductColorRequestDto Map(GetAllProductColorRequest model)
        => new()
        {
            Title = model.Title,
            Pagination = model.Pagination
        };

    public GetProductColorResponse Map(ProductColor model)
        => new()
        {
            Id = model.Id,
            Title = model.Title
        };

    public PagedResult<GetAllProductColorResponse> Map(PagedResult<ProductColor> model)
    {
        var items = model.Items
            .Select(x => new GetAllProductColorResponse { Id = x.Id, Title = x.Title })
            .ToList();

        return PagedResult<GetAllProductColorResponse>.Create(items, model);
    }
}
