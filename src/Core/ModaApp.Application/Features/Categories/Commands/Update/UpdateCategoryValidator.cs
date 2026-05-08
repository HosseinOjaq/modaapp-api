using FluentValidation;
using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Categories.Commands;

public sealed class UpdateCategoryValidator : AbstractValidator<UpdateCategoryRequest>
{
    public UpdateCategoryValidator(ICategoryRepository categoryRepository)
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(ValidationMessages.NameRequired);

        RuleFor(x => x).CustomAsync(async (req, ctx, ct) =>
        {
            if (req.ParentCategoryId.HasValue && req.ParentCategoryId.Value == req.Id)
                ctx.AddFailure(nameof(req.ParentCategoryId), "دسته والد نمی‌تواند خود رکورد باشد");
            else if (req.ParentCategoryId.HasValue &&
                     !await categoryRepository.AnyAsync(c => c.Id == req.ParentCategoryId.Value, ct))
                ctx.AddFailure(nameof(req.ParentCategoryId), ValidationMessages.ParentCategoryNotFound);
            else if (await categoryRepository.AnyAsync(
                         c => c.Id != req.Id && c.ParentCategoryId == req.ParentCategoryId && c.Name == req.Name.Trim(), ct))
                ctx.AddFailure(nameof(req.Name), ValidationMessages.DuplicateName);
        });
    }
}
