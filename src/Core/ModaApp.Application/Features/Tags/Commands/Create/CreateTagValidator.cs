using FluentValidation;
using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Tags.Commands;

public sealed class CreateTagValidator : AbstractValidator<CreateTagRequest>
{
    public CreateTagValidator(ITagRepository tagRepository)
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage(ValidationMessages.TitleRequired)
            .MustAsync(async (title, ct) =>
                !await tagRepository.AnyAsync(t => t.Title == title.Trim(), ct))
            .WithMessage(ValidationMessages.DuplicateTitle);
    }
}
