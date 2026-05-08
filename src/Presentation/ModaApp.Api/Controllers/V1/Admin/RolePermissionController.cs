using Asp.Versioning;
using MediatR;
using ModaApp.Api.Attributes;
using ModaApp.Application.Features.RolePermissions.Commands;
using ModaApp.Application.Features.RolePermissions.Queries;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Enums;
using ModaApp.WebFramework.Api;
using Microsoft.AspNetCore.Mvc;

namespace ModaApp.Api.Controllers.V1.Admin;

[ApiVersion("1")]
[ControllerInfo(PermissionType.Admin, PermissionType.Admin)]
public sealed class RolePermissionController(ISender mediator) : BaseApiAdminController
{
    [HttpPost("get-all")]
    public async Task<ApiResult<PagedResult<GetAllRolePermissionResponse>>> GetAll(GetAllRolePermissionRequest request)
        => await mediator.Send(request);

    [HttpPost("get")]
    public async Task<ApiResult<GetRolePermissionResponse?>> Get(GetRolePermissionRequest request)
        => await mediator.Send(request);

    [HttpPost("create")]
    public async Task<ApiResult<CreateRolePermissionResponse>> Create(CreateRolePermissionRequest request)
        => await mediator.Send(request);

    [HttpDelete("delete")]
    public async Task<ApiResult> Delete(DeleteRolePermissionRequest request)
        => await mediator.Send(request);
}
