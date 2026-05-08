using Asp.Versioning;
using MediatR;
using ModaApp.Api.Attributes;
using ModaApp.Application.Features.UserRoles.Commands;
using ModaApp.Application.Features.UserRoles.Queries;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Enums;
using ModaApp.WebFramework.Api;
using Microsoft.AspNetCore.Mvc;

namespace ModaApp.Api.Controllers.V1.Admin;

[ApiVersion("1")]
[ControllerInfo(PermissionType.Admin, PermissionType.Admin)]
public sealed class UserRoleController(ISender mediator) : BaseApiAdminController
{
    [HttpPost("get-all")]
    public async Task<ApiResult<PagedResult<GetAllUserRoleResponse>>> GetAll(GetAllUserRoleRequest request)
        => await mediator.Send(request);

    [HttpPost("get")]
    public async Task<ApiResult<GetUserRoleResponse?>> Get(GetUserRoleRequest request)
        => await mediator.Send(request);

    [HttpPost("create")]
    public async Task<ApiResult<CreateUserRoleResponse>> Create(CreateUserRoleRequest request)
        => await mediator.Send(request);

    [HttpDelete("delete")]
    public async Task<ApiResult> Delete(DeleteUserRoleRequest request)
        => await mediator.Send(request);
}
