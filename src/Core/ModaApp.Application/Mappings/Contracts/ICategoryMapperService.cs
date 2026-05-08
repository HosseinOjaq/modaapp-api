using ModaApp.Domain.Entities;
using ModaApp.Domain.Dtos.Categories;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Application.Features.Categories.Queries;

namespace ModaApp.Application.Mappings.Contracts;

public interface ICategoryMapperService
{
    GetCategoryResponse Map(Category model);
    PagedResult<GetAllCategoryResponse> Map(PagedResult<Category> categories);
    GetAllCategoryRequestDto Map(GetAllCategoryRequest model);
}
