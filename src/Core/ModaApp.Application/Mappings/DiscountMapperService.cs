using ModaApp.Domain.Entities;
using ModaApp.Domain.Dtos.Discounts;
using ModaApp.Application.Features.Discounts.Queries;
using ModaApp.Application.Mappings.Contracts;

namespace ModaApp.Application.Mappings;

public sealed class DiscountMapperService : IDiscountMapperService
{
    public GetAllDiscountRequestDto Map(GetAllDiscountRequest model)
        => new()
        {
            TargetType = model.TargetType,
            ProductId = model.ProductId,
            UserId = model.UserId,
            CategoryId = model.CategoryId,
            ProductSizeId = model.ProductSizeId,
            ProductColorId = model.ProductColorId,
            ValueType = model.ValueType,
            IsActive = model.IsActive,
            Pagination = model.Pagination
        };

    public GetDiscountResponse Map(Discount model)
        => new()
        {
            Id = model.Id,
            TargetType = model.TargetType,
            ProductId = model.ProductId,
            UserId = model.UserId,
            CategoryId = model.CategoryId,
            ProductSizeId = model.ProductSizeId,
            ProductColorId = model.ProductColorId,
            TargetProductTitle = model.Product?.Title,
            TargetUserName = model.User?.UserName,
            TargetCategoryName = model.Category?.Name,
            TargetProductSizeTitle = model.ProductSize?.Title,
            TargetProductColorTitle = model.ProductColor?.Title,
            ValueType = model.ValueType,
            Value = model.Value,
            MinDiscountAmount = model.MinDiscountAmount,
            MaxDiscountAmount = model.MaxDiscountAmount,
            IsActive = model.IsActive
        };

    public PagedResult<GetAllDiscountResponse> Map(PagedResult<Discount> model)
    {
        var items = model.Items
            .Select(x => new GetAllDiscountResponse
            {
                Id = x.Id,
                TargetType = x.TargetType,
                ProductId = x.ProductId,
                UserId = x.UserId,
                CategoryId = x.CategoryId,
                ProductSizeId = x.ProductSizeId,
                ProductColorId = x.ProductColorId,
                TargetProductTitle = x.Product?.Title,
                TargetUserName = x.User?.UserName,
                TargetCategoryName = x.Category?.Name,
                TargetProductSizeTitle = x.ProductSize?.Title,
                TargetProductColorTitle = x.ProductColor?.Title,
                ValueType = x.ValueType,
                Value = x.Value,
                MinDiscountAmount = x.MinDiscountAmount,
                MaxDiscountAmount = x.MaxDiscountAmount,
                IsActive = x.IsActive
            })
            .ToList();

        return PagedResult<GetAllDiscountResponse>.Create(items, model);
    }
}
