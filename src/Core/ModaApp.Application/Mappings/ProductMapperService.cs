using ModaApp.Domain.Entities;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.Products;
using ModaApp.Application.Features.Products.Queries;
using ModaApp.Application.Mappings.Contracts;

namespace ModaApp.Application.Mappings;

public sealed class ProductMapperService : IProductMapperService
{
    public GetAllProductRequestDto Map(GetAllProductRequest model)
        => new()
        {
            Title = model.Title,
            CategoryId = model.CategoryId,
            BrandId = model.BrandId,
            Active = model.Active,
            Pagination = model.Pagination
        };

    public GetProductResponse Map(Product model)
        => new()
        {
            Id = model.Id,
            Title = model.Title,
            Description = model.Description,
            ShippingTime = model.ShippingTime,
            CategoryId = model.CategoryId,
            BrandId = model.BrandId,
            Active = model.Active
        };

    public PagedResult<GetAllProductResponse> Map(PagedResult<Product> model)
    {
        var items = model.Items
            .Select(x => new GetAllProductResponse
            {
                Id = x.Id,
                Title = x.Title,
                Description = x.Description,
                ShippingTime = x.ShippingTime,
                CategoryId = x.CategoryId,
                BrandId = x.BrandId,
                Active = x.Active
            })
            .ToList();

        return PagedResult<GetAllProductResponse>.Create(items, model);
    }
}
