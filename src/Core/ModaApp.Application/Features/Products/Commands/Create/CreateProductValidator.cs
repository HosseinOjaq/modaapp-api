using FluentValidation;
using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Products.Commands;

public sealed class CreateProductValidator : AbstractValidator<CreateProductRequest>
{
    public CreateProductValidator(
        IProductRepository productRepository,
        ICategoryRepository categoryRepository,
        IBrandRepository brandRepository)
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage(ValidationMessages.TitleRequired)
            .MustAsync(async (title, ct) =>
                !await productRepository.AnyAsync(p => p.Title == title.Trim(), ct))
            .WithMessage(ValidationMessages.DuplicateTitle);

        RuleFor(x => x.Description)
            .NotEmpty();

        RuleFor(x => x.ShippingTime)
            .NotEmpty();

        RuleFor(x => x.CategoryId)
            .MustAsync(async (id, ct) => await categoryRepository.AnyAsync(c => c.Id == id, ct))
            .WithMessage(ValidationMessages.CategoryNotFound);

        RuleFor(x => x.BrandId)
            .MustAsync(async (id, ct) => await brandRepository.AnyAsync(b => b.Id == id, ct))
            .WithMessage(ValidationMessages.InvalidId);
    }
}
