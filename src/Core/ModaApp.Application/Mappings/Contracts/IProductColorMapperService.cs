using ModaApp.Domain.Entities;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.ProductColors;
using ModaApp.Application.Features.ProductColors.Queries;

namespace ModaApp.Application.Mappings.Contracts;

public interface IProductColorMapperService
{
    GetProductColorResponse Map(ProductColor model);
    PagedResult<GetAllProductColorResponse> Map(PagedResult<ProductColor> page);
    GetAllProductColorRequestDto Map(GetAllProductColorRequest model);
}
