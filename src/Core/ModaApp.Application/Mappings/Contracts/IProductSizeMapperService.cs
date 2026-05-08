using ModaApp.Domain.Entities;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.ProductSizes;
using ModaApp.Application.Features.ProductSizes.Queries;

namespace ModaApp.Application.Mappings.Contracts;

public interface IProductSizeMapperService
{
    GetProductSizeResponse Map(ProductSize model);
    PagedResult<GetAllProductSizeResponse> Map(PagedResult<ProductSize> page);
    GetAllProductSizeRequestDto Map(GetAllProductSizeRequest model);
}
