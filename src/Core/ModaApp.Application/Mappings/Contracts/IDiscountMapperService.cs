using ModaApp.Domain.Entities;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.Discounts;
using ModaApp.Application.Features.Discounts.Queries;

namespace ModaApp.Application.Mappings.Contracts;

public interface IDiscountMapperService
{
    GetDiscountResponse Map(Discount model);
    PagedResult<GetAllDiscountResponse> Map(PagedResult<Discount> page);
    GetAllDiscountRequestDto Map(GetAllDiscountRequest model);
}
