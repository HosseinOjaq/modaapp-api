using FluentValidation;
using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.Roles.Commands;

public sealed class UpdateRoleValidator : AbstractValidator<UpdateRoleRequest>
{
    public UpdateRoleValidator(IRoleRepository repository)
    {
        RuleFor(x => x.Title)
            .NotEmpty().WithMessage(ValidationMessages.TitleRequired);

        RuleFor(x => x)
            .MustAsync(async (req, ct) =>
                !await repository.AnyAsync(r => r.Title == req.Title.Trim() && r.Id != req.Id, ct))
            .WithMessage(ValidationMessages.DuplicateTitle);
    }
}
