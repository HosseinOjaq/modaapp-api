using FluentValidation;
using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Enums;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Discounts.Commands;

public sealed class UpdateDiscountValidator : AbstractValidator<UpdateDiscountRequest>
{
    public UpdateDiscountValidator(
        IDiscountRepository discountRepository,
        IProductRepository productRepository,
        IUserRepository userRepository,
        ICategoryRepository categoryRepository,
        IProductSizeRepository productSizeRepository,
        IProductColorRepository productColorRepository,
        IProductVariantRepository productVariantRepository)
    {
        RuleFor(x => x.Id)
            .MustAsync(async (id, ct) => await discountRepository.AnyAsync(d => d.Id == id, ct))
            .WithMessage(ValidationMessages.InvalidId);

        RuleFor(x => x).Custom(ValidateTargetConsistency);

        RuleFor(x => x.ProductId)
            .MustAsync(async (id, ct) => !id.HasValue || await productRepository.AnyAsync(p => p.Id == id.Value, ct))
            .When(x => x.TargetType == DiscountTargetType.Product)
            .WithMessage(ValidationMessages.ProductNotFound);

        RuleFor(x => x.UserId)
            .MustAsync(async (id, _) => !id.HasValue || await userRepository.AnyAsync(u => u.Id == id!.Value))
            .When(x => x.TargetType == DiscountTargetType.User)
            .WithMessage(ValidationMessages.InvalidId);

        RuleFor(x => x.CategoryId)
            .MustAsync(async (id, ct) => !id.HasValue || await categoryRepository.AnyAsync(c => c.Id == id!.Value, ct))
            .When(x => x.TargetType == DiscountTargetType.Category)
            .WithMessage(ValidationMessages.CategoryNotFound);

        RuleFor(x => x.ProductSizeId)
            .MustAsync(async (id, ct) => !id.HasValue || await productSizeRepository.AnyAsync(s => s.Id == id!.Value, ct))
            .When(x => x.TargetType == DiscountTargetType.Product && x.ProductSizeId.HasValue)
            .WithMessage(ValidationMessages.ProductSizeNotFound);

        RuleFor(x => x.ProductColorId)
            .MustAsync(async (id, ct) => !id.HasValue || await productColorRepository.AnyAsync(c => c.Id == id!.Value, ct))
            .When(x => x.TargetType == DiscountTargetType.Product && x.ProductColorId.HasValue)
            .WithMessage(ValidationMessages.ProductColorNotFound);

        RuleFor(x => x).MustAsync(async (req, ct) =>
            req.TargetType != DiscountTargetType.Product
            || (!req.ProductSizeId.HasValue && !req.ProductColorId.HasValue)
            || (req.ProductId.HasValue && await productVariantRepository.ExistsForProductWithOptionalSizeColorAsync(
                req.ProductId.Value,
                req.ProductSizeId,
                req.ProductColorId,
                ct)))
            .When(x => x.TargetType == DiscountTargetType.Product)
            .WithMessage(ValidationMessages.DiscountVariantScopeInvalid);

        RuleFor(x => x.Value)
            .GreaterThan(0)
            .When(x => x.ValueType == DiscountValueType.FixedAmount);

        RuleFor(x => x.Value)
            .InclusiveBetween(0.01m, 100m)
            .When(x => x.ValueType == DiscountValueType.Percent);

        RuleFor(x => x).Custom(ValidateMinMax);

        RuleFor(x => x).CustomAsync(async (req, ctx, ct) =>
        {
            if (await discountRepository.ExistsActiveSameTargetAsync(
                    req.TargetType,
                    req.ProductId,
                    req.UserId,
                    req.CategoryId,
                    req.ProductSizeId,
                    req.ProductColorId,
                    req.Id,
                    ct) && req.IsActive)
                ctx.AddFailure(ValidationMessages.DuplicateDiscount);
        });
    }

    private static void ValidateTargetConsistency(UpdateDiscountRequest req, ValidationContext<UpdateDiscountRequest> ctx)
    {
        switch (req.TargetType)
        {
            case DiscountTargetType.Product when !req.ProductId.HasValue || req.UserId.HasValue || req.CategoryId.HasValue:
                ctx.AddFailure(ValidationMessages.DiscountTargetMismatch);
                break;
            case DiscountTargetType.User when !req.UserId.HasValue || req.ProductId.HasValue || req.CategoryId.HasValue
                                                                          || req.ProductSizeId.HasValue || req.ProductColorId.HasValue:
                ctx.AddFailure(ValidationMessages.DiscountTargetMismatch);
                break;
            case DiscountTargetType.Category when !req.CategoryId.HasValue || req.ProductId.HasValue || req.UserId.HasValue
                                                                                  || req.ProductSizeId.HasValue || req.ProductColorId.HasValue:
                ctx.AddFailure(ValidationMessages.DiscountTargetMismatch);
                break;
        }

        if (req.TargetType != DiscountTargetType.Product && (req.ProductSizeId.HasValue || req.ProductColorId.HasValue))
            ctx.AddFailure(ValidationMessages.DiscountSizeColorOnlyForProduct);
    }

    private static void ValidateMinMax(UpdateDiscountRequest req, ValidationContext<UpdateDiscountRequest> ctx)
    {
        if (req.MinDiscountAmount is null || req.MaxDiscountAmount is null)
            return;
        if (req.MinDiscountAmount > req.MaxDiscountAmount)
            ctx.AddFailure(ValidationMessages.DiscountMinMaxInvalid);
    }
}
