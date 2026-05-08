using FluentValidation;
using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Tags.Commands;

public sealed class UpdateTagValidator : AbstractValidator<UpdateTagRequest>
{
    public UpdateTagValidator(ITagRepository tagRepository)
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage(ValidationMessages.TitleRequired);

        RuleFor(x => x).CustomAsync(async (req, ctx, ct) =>
        {
            if (await tagRepository.AnyAsync(t => t.Id != req.Id && t.Title == req.Title.Trim(), ct))
                ctx.AddFailure(ValidationMessages.DuplicateTitle);
        });
    }
}
