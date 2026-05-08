using Asp.Versioning;
using MediatR;
using ModaApp.Api.Attributes;
using ModaApp.Application.Features.ProductFiles.Commands;
using ModaApp.Application.Features.ProductFiles.Queries;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Enums;
using ModaApp.WebFramework.Api;
using Microsoft.AspNetCore.Mvc;

namespace ModaApp.Api.Controllers.V1.Admin;

/// <summary>مدیریت فایل/تصویر محصول</summary>
[ApiVersion("1")]
[ControllerInfo(PermissionType.Admin, PermissionType.Admin)]
public sealed class ProductFileController(ISender mediator) : BaseApiAdminController
{
    [HttpPost("get-all")]
    public async Task<ApiResult<PagedResult<GetAllProductFileResponse>>> GetAll(GetAllProductFileRequest request)
        => await mediator.Send(request);

    [HttpPost("get")]
    public async Task<ApiResult<GetProductFileResponse?>> Get(GetProductFileRequest request)
        => await mediator.Send(request);

    [HttpPost("create")]
    public async Task<ApiResult<CreateProductFileResponse>> Create(CreateProductFileRequest request)
        => await mediator.Send(request);

    [HttpPut("update")]
    public async Task<ApiResult> Update(UpdateProductFileRequest request)
        => await mediator.Send(request);

    [HttpDelete("delete")]
    public async Task<ApiResult> Delete(DeleteProductFileRequest request)
        => await mediator.Send(request);
}
