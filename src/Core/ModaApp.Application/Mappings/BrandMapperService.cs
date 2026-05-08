using ModaApp.Domain.Entities;
using ModaApp.Domain.Dtos.Brands;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Application.Features.Brands.Queries;
using ModaApp.Application.Mappings.Contracts;

namespace ModaApp.Application.Mappings;

public sealed class BrandMapperService : IBrandMapperService
{
    public GetAllBrandRequestDto Map(GetAllBrandRequest model)
        => new()
        {
            Title = model.Title,
            CategoryId = model.CategoryId,
            Pagination = model.Pagination
        };

    public GetBrandResponse Map(Brand model)
        => new()
        {
            Id = model.Id,
            Title = model.Title,
            CategoryId = model.CategoryId
        };

    public PagedResult<GetAllBrandResponse> Map(PagedResult<Brand> model)
    {
        var items = model.Items
            .Select(x => new GetAllBrandResponse
            {
                Id = x.Id,
                Title = x.Title,
                CategoryId = x.CategoryId
            })
            .ToList();

        return PagedResult<GetAllBrandResponse>.Create(items, model);
    }
}
