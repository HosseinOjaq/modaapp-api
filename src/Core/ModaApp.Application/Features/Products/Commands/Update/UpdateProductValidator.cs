using FluentValidation;
using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Products.Commands;

public sealed class UpdateProductValidator : AbstractValidator<UpdateProductRequest>
{
    public UpdateProductValidator(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        IBrandRepository brandRepository)
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage(ValidationMessages.TitleRequired);

        RuleFor(x => x.Description)
            .NotEmpty();

        RuleFor(x => x.ShippingTime)
            .NotEmpty();

        RuleFor(x => x).CustomAsync(async (req, ctx, ct) =>
        {
            if (await productRepository.AnyAsync(p => p.Id != req.Id && p.Title == req.Title.Trim(), ct))
                ctx.AddFailure(ValidationMessages.DuplicateTitle);
        });

        RuleFor(x => x.CategoryId)
            .MustAsync(async (id, ct) => await categoryRepository.AnyAsync(c => c.Id == id, ct))
            .WithMessage(ValidationMessages.CategoryNotFound);

        RuleFor(x => x.BrandId)
            .MustAsync(async (id, ct) => await brandRepository.AnyAsync(b => b.Id == id, ct))
            .WithMessage(ValidationMessages.InvalidId);
    }
}
