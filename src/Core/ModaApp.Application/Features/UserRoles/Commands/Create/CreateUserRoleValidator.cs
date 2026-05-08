using FluentValidation;
using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.UserRoles.Commands;

public sealed class CreateUserRoleValidator : AbstractValidator<CreateUserRoleRequest>
{
    public CreateUserRoleValidator(
        IUserRepository userRepository,
        IRoleRepository roleRepository,
        IUserRoleRepository userRoleRepository)
    {
        RuleFor(x => x.UserId)
            .MustAsync(async (id, ct) => await userRepository.FindAsync(id, ct) is not null)
            .WithMessage(ValidationMessages.UserNotFound);

        RuleFor(x => x.RoleId)
            .MustAsync(async (id, ct) => await roleRepository.GetAsNoTrackingAsync(id) is not null)
            .WithMessage(ValidationMessages.RoleNotFound);

        RuleFor(x => x)
            .MustAsync(async (req, ct) =>
                !await userRoleRepository.AnyAsync(u => u.UserId == req.UserId && u.RoleId == req.RoleId, ct))
            .WithMessage(ValidationMessages.DuplicateUserRole);
    }
}
