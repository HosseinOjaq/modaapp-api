using ModaApp.Domain.Entities;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.Products;
using ModaApp.Application.Features.Products.Queries;

namespace ModaApp.Application.Mappings.Contracts;

public interface IProductMapperService
{
    GetProductResponse Map(Product model);
    PagedResult<GetAllProductResponse> Map(PagedResult<Product> page);
    GetAllProductRequestDto Map(GetAllProductRequest model);
}
