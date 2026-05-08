using ModaApp.Domain.Entities;
using ModaApp.Domain.Dtos.Brands;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Application.Features.Brands.Queries;

namespace ModaApp.Application.Mappings.Contracts;

public interface IBrandMapperService
{
    GetBrandResponse Map(Brand model);
    PagedResult<GetAllBrandResponse> Map(PagedResult<Brand> brands);
    GetAllBrandRequestDto Map(GetAllBrandRequest model);
}
