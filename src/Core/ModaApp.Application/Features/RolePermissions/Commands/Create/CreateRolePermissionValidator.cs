using FluentValidation;
using ModaApp.Application.Common.Messages;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.RolePermissions.Commands;

public sealed class CreateRolePermissionValidator : AbstractValidator<CreateRolePermissionRequest>
{
    public CreateRolePermissionValidator(
        IRoleRepository roleRepository,
        IPermissionCatalogRepository permissionCatalogRepository,
        IRolePermissionRepository rolePermissionRepository)
    {
        RuleFor(x => x.RoleId)
            .MustAsync(async (id, ct) => await roleRepository.GetAsNoTrackingAsync(id) is not null)
            .WithMessage(ValidationMessages.RoleNotFound);

        RuleFor(x => x.PermissionId)
            .MustAsync(async (id, ct) => await permissionCatalogRepository.GetAsNoTrackingAsync(id) is not null)
            .WithMessage(ValidationMessages.InvalidId);

        RuleFor(x => x)
            .MustAsync(async (req, ct) =>
                !await rolePermissionRepository.AnyAsync(
                    r => r.RoleId == req.RoleId && r.PermissionId == req.PermissionId, ct))
            .WithMessage(ValidationMessages.DuplicateRolePermission);
    }
}
