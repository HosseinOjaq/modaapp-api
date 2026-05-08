using FluentValidation;
using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.ProductVariants.Commands;

public sealed class CreateProductVariantValidator : AbstractValidator<CreateProductVariantRequest>
{
    public CreateProductVariantValidator(
        IProductRepository productRepository,
        IProductSizeRepository productSizeRepository,
        IProductColorRepository productColorRepository,
        IProductVariantRepository variantRepository)
    {
        RuleFor(x => x.ProductId)
            .MustAsync(async (id, ct) => await productRepository.AnyAsync(p => p.Id == id, ct))
            .WithMessage(ValidationMessages.ProductNotFound);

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
            if (await variantRepository.CombinationExistsAsync(req.ProductId, req.ProductSizeId, req.ProductColorId, null, ct))
                ctx.AddFailure(ValidationMessages.DuplicateProductVariant);
        });
    }
}
