using Asp.Versioning;
using MediatR;
using ModaApp.Api.Attributes;
using ModaApp.Application.Features.PermissionCatalog.Queries;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Enums;
using ModaApp.WebFramework.Api;
using Microsoft.AspNetCore.Mvc;

namespace ModaApp.Api.Controllers.V1.Admin;

/// <summary>فهرست مجوزهای سیستم (خواندنی؛ مقادیر از طریق migration/seed)</summary>
[ApiVersion("1")]
[ControllerInfo(PermissionType.Admin, PermissionType.Admin)]
public sealed class PermissionCatalogController(ISender mediator) : BaseApiAdminController
{
    [HttpPost("get-all")]
    public async Task<ApiResult<PagedResult<GetAllPermissionCatalogResponse>>> GetAll(GetAllPermissionCatalogRequest request)
        => await mediator.Send(request);

    [HttpPost("get")]
    public async Task<ApiResult<GetPermissionCatalogResponse?>> Get(GetPermissionCatalogRequest request)
        => await mediator.Send(request);
}
