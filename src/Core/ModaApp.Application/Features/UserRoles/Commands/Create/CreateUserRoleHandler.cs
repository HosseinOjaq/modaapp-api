using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.UserRoles.Commands;

public sealed class CreateUserRoleHandler(IUnitOfWork uow, IUserRoleRepository repository)
    : IRequestHandler<CreateUserRoleRequest, OperationResult<CreateUserRoleResponse>>
{
    public async Task<OperationResult<CreateUserRoleResponse>> Handle(CreateUserRoleRequest request, CancellationToken cancellationToken)
    {
        var entity = UserRole.Create(request.UserId, request.RoleId);
        repository.Add(entity);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult<CreateUserRoleResponse>.Fail();

        return new CreateUserRoleResponse { Id = entity.Id };
    }
}
