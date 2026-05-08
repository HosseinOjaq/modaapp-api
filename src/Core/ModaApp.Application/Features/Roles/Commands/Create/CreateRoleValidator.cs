using FluentValidation;
using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Roles.Commands;

public sealed class CreateRoleValidator : AbstractValidator<CreateRoleRequest>
{
    public CreateRoleValidator(IRoleRepository repository)
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage(ValidationMessages.TitleRequired)
            .MustAsync(async (title, ct) =>
                !await repository.AnyAsync(r => r.Title == title.Trim(), ct))
            .WithMessage(ValidationMessages.DuplicateTitle);
    }
}
