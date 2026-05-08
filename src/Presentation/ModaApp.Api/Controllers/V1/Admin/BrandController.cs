using Asp.Versioning;
using MediatR;
using ModaApp.Api.Attributes;
using ModaApp.Application.Features.Brands.Commands;
using ModaApp.Application.Features.Brands.Queries;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Enums;
using ModaApp.WebFramework.Api;
using Microsoft.AspNetCore.Mvc;

namespace ModaApp.Api.Controllers.V1.Admin;

/// <summary>
/// مدیریت برندها (ادمین)
/// </summary>
[ApiVersion("1")]
[ControllerInfo(PermissionType.Admin, PermissionType.Admin)]
public sealed class BrandController(ISender mediator) : BaseApiAdminController
{
    [HttpPost("get-all")]
    public async Task<ApiResult<PagedResult<GetAllBrandResponse>>> GetAll(GetAllBrandRequest request)
        => await mediator.Send(request);

    [HttpPost("get")]
    public async Task<ApiResult<GetBrandResponse?>> Get(GetBrandRequest request)
        => await mediator.Send(request);

    [HttpPost("create")]
    public async Task<ApiResult<CreateBrandResponse>> Create(CreateBrandRequest request)
        => await mediator.Send(request);

    [HttpPut("update")]
    public async Task<ApiResult> Update(UpdateBrandRequest request)
        => await mediator.Send(request);

    [HttpDelete("delete")]
    public async Task<ApiResult> Delete(DeleteBrandRequest request)
        => await mediator.Send(request);
}
