using ModaApp.Domain.Entities;
using ModaApp.Domain.Dtos.ProductVariants;
using ModaApp.Application.Features.ProductVariants.Queries;

namespace ModaApp.Application.Mappings.Contracts;

public interface IProductVariantMapperService
{
    GetProductVariantResponse Map(ProductVariant model);
    PagedResult<GetAllProductVariantResponse> Map(PagedResult<ProductVariant> page);
    GetAllProductVariantRequestDto Map(GetAllProductVariantRequest model);
}
