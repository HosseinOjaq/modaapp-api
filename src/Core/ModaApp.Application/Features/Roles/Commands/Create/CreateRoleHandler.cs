using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using ModaApp.Application.Common.Contracts;

namespace ModaApp.Application.Features.Roles.Commands;

public sealed class CreateRoleHandler(IUnitOfWork uow, IRoleRepository repository)
    : IRequestHandler<CreateRoleRequest, OperationResult<CreateRoleResponse>>
{
    public async Task<OperationResult<CreateRoleResponse>> Handle(CreateRoleRequest request, CancellationToken cancellationToken)
    {
        var entity = Role.Create(request.Title.Trim());
        repository.Add(entity);

        var saveResult = await uow.SaveChangesAsync(cancellationToken);
        if (!saveResult.IsSuccess)
            return OperationResult<CreateRoleResponse>.Fail();

        return new CreateRoleResponse { Id = entity.Id };
    }
}
