using Asp.Versioning;
using MediatR;
using ModaApp.Api.Attributes;
using ModaApp.Application.Features.PageVisits.Commands;
using ModaApp.Application.Features.PageVisits.Queries;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Enums;
using ModaApp.WebFramework.Api;
using Microsoft.AspNetCore.Mvc;

namespace ModaApp.Api.Controllers.V1.Admin;

[ApiVersion("1")]
[ControllerInfo(PermissionType.Admin, PermissionType.Admin)]
public sealed class PageVisitController(ISender mediator) : BaseApiAdminController
{
    [HttpPost("get-all")]
    public async Task<ApiResult<PagedResult<GetAllPageVisitResponse>>> GetAll(GetAllPageVisitRequest request)
        => await mediator.Send(request);

    [HttpPost("get")]
    public async Task<ApiResult<GetPageVisitResponse?>> Get(GetPageVisitRequest request)
        => await mediator.Send(request);

    [HttpPost("create")]
    public async Task<ApiResult<CreatePageVisitResponse>> Create(CreatePageVisitRequest request)
        => await mediator.Send(request);

    [HttpPut("update")]
    public async Task<ApiResult> Update(UpdatePageVisitRequest request)
        => await mediator.Send(request);

    [HttpDelete("delete")]
    public async Task<ApiResult> Delete(DeletePageVisitRequest request)
        => await mediator.Send(request);
}
