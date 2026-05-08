using FluentValidation;
using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Brands.Commands;

public sealed class UpdateBrandValidator : AbstractValidator<UpdateBrandRequest>
{
    public UpdateBrandValidator(IBrandRepository brandRepository, ICategoryRepository categoryRepository)
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage(ValidationMessages.TitleRequired);

        RuleFor(x => x.CategoryId)
            .MustAsync(async (id, ct) => await categoryRepository.AnyAsync(c => c.Id == id, ct))
            .WithMessage(ValidationMessages.CategoryNotFound);

        RuleFor(x => x).CustomAsync(async (req, ctx, ct) =>
        {
            if (await brandRepository.AnyAsync(
                    b => b.Id != req.Id && b.CategoryId == req.CategoryId && b.Title == req.Title.Trim(), ct))
                ctx.AddFailure(ValidationMessages.DuplicateTitle);
        });
    }
}
