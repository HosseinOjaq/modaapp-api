using ModaApp.Domain.Entities;
using ModaApp.Domain.Dtos.Categories;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Application.Features.Categories.Queries;
using ModaApp.Application.Mappings.Contracts;

namespace ModaApp.Application.Mappings;

public sealed class CategoryMapperService : ICategoryMapperService
{
    public GetAllCategoryRequestDto Map(GetAllCategoryRequest model)
        => new()
        {
            Name = model.Name,
            ParentCategoryId = model.ParentCategoryId,
            Pagination = model.Pagination
        };

    public GetCategoryResponse Map(Category model)
        => new()
        {
            Id = model.Id,
            Name = model.Name,
            ParentCategoryId = model.ParentCategoryId
        };

    public PagedResult<GetAllCategoryResponse> Map(PagedResult<Category> model)
    {
        var items = model.Items
            .Select(x => new GetAllCategoryResponse
            {
                Id = x.Id,
                Name = x.Name,
                ParentCategoryId = x.ParentCategoryId
            })
            .ToList();

        return PagedResult<GetAllCategoryResponse>.Create(items, model);
    }
}
