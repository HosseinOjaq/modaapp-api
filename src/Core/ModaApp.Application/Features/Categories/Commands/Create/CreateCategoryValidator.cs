using FluentValidation;
using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Categories.Commands;

public sealed class CreateCategoryValidator : AbstractValidator<CreateCategoryRequest>
{
    public CreateCategoryValidator(ICategoryRepository categoryRepository)
    {
        RuleFor(x => x.Name)
            .NotEmpty().WithMessage(ValidationMessages.NameRequired);

        RuleFor(x => x.ParentCategoryId)
            .MustAsync(async (parentId, ct) =>
                !parentId.HasValue || await categoryRepository.AnyAsync(c => c.Id == parentId.Value, ct))
            .WithMessage(ValidationMessages.ParentCategoryNotFound);

        RuleFor(x => x).CustomAsync(async (req, ctx, ct) =>
        {
            if (await categoryRepository.AnyAsync(
                    c => c.ParentCategoryId == req.ParentCategoryId && c.Name == req.Name.Trim(), ct))
                ctx.AddFailure(ValidationMessages.DuplicateName);
        });
    }
}
