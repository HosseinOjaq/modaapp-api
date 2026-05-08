using Asp.Versioning;
using MediatR;
using ModaApp.Api.Attributes;
using ModaApp.Application.Features.Users.Commands;
using ModaApp.Application.Features.Users.Queries;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Enums;
using ModaApp.WebFramework.Api;
using Microsoft.AspNetCore.Mvc;

namespace ModaApp.Api.Controllers.V1.Admin;

/// <summary>مدیریت کاربران و وضعیت حساب.</summary>
[ApiVersion("1")]
[ControllerInfo(PermissionType.Admin, PermissionType.Admin)]
public sealed class UserController(ISender mediator) : BaseApiAdminController
{
    [HttpPost("get-all")]
    public async Task<ApiResult<PagedResult<AdminUserListItemResponse>>> GetAll([FromBody] GetAllUsersRequest request)
        => await mediator.Send(request);

    [HttpPost("get")]
    public async Task<ApiResult<AdminUserDetailsResponse>> Get([FromBody] GetUserForAdminRequest request)
        => await mediator.Send(request);

    [HttpPut("update")]
    public async Task<ApiResult> Update([FromBody] AdminUpdateUserRequest request)
        => await mediator.Send(request);

    [HttpPut("set-active")]
    public async Task<ApiResult> SetActive([FromBody] AdminSetUserActiveRequest request)
        => await mediator.Send(request);

    [HttpPut("reset-password")]
    public async Task<ApiResult> ResetPassword([FromBody] AdminResetUserPasswordRequest request)
        => await mediator.Send(request);
}
