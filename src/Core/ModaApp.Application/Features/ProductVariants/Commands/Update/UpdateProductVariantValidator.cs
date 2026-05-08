using FluentValidation;
using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.ProductVariants.Commands;

public sealed class UpdateProductVariantValidator : AbstractValidator<UpdateProductVariantRequest>
{
    public UpdateProductVariantValidator(
        IProductVariantRepository variantRepository,
        IProductSizeRepository productSizeRepository,
        IProductColorRepository productColorRepository)
    {
        RuleFor(x => x.Id)
            .MustAsync(async (id, ct) => await variantRepository.AnyAsync(v => v.Id == id, ct))
            .WithMessage(ValidationMessages.InvalidId);

        RuleFor(x => x.ProductSizeId)
            .MustAsync(async (id, ct) => await productSizeRepository.AnyAsync(s => s.Id == id, ct))
            .WithMessage(ValidationMessages.ProductSizeNotFound);

        RuleFor(x => x.ProductColorId)
            .MustAsync(async (id, ct) => await productColorRepository.AnyAsync(c => c.Id == id, ct))
            .WithMessage(ValidationMessages.ProductColorNotFound);

        RuleFor(x => x.Price)
            .GreaterThan(0);

        RuleFor(x => x.Count)
            .GreaterThanOrEqualTo(0);

        RuleFor(x => x).CustomAsync(async (req, ctx, ct) =>
        {
            var variant = await variantRepository.FindAsync(req.Id);
            if (variant is null)
                return;

            if (await variantRepository.CombinationExistsAsync(
                    variant.ProductId,
                    req.ProductSizeId,
                    req.ProductColorId,
                    req.Id,
                    ct))
                ctx.AddFailure(ValidationMessages.DuplicateProductVariant);
        });
    }
}
