using ModaApp.Domain.Entities;
using ModaApp.Domain.Dtos.ProductVariants;
using ModaApp.Application.Features.ProductVariants.Queries;
using ModaApp.Application.Mappings.Contracts;

namespace ModaApp.Application.Mappings;

public sealed class ProductVariantMapperService : IProductVariantMapperService
{
    public GetAllProductVariantRequestDto Map(GetAllProductVariantRequest model)
        => new()
        {
            ProductId = model.ProductId,
            ProductSizeId = model.ProductSizeId,
            ProductColorId = model.ProductColorId,
            Pagination = model.Pagination
        };

    public GetProductVariantResponse Map(ProductVariant model)
        => new()
        {
            Id = model.Id,
            ProductId = model.ProductId,
            ProductSizeId = model.ProductSizeId,
            ProductSizeTitle = model.ProductSize.Title,
            ProductColorId = model.ProductColorId,
            ProductColorTitle = model.ProductColor.Title,
            Price = model.Price,
            Count = model.Count
        };

    public PagedResult<GetAllProductVariantResponse> Map(PagedResult<ProductVariant> model)
    {
        var items = model.Items
            .Select(x => new GetAllProductVariantResponse
            {
                Id = x.Id,
                ProductId = x.ProductId,
                ProductSizeId = x.ProductSizeId,
                ProductSizeTitle = x.ProductSize.Title,
                ProductColorId = x.ProductColorId,
                ProductColorTitle = x.ProductColor.Title,
                Price = x.Price,
                Count = x.Count
            })
            .ToList();

        return PagedResult<GetAllProductVariantResponse>.Create(items, model);
    }
}
