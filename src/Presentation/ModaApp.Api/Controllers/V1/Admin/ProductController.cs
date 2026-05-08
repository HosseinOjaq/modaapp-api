using Asp.Versioning;
using MediatR;
using ModaApp.Api.Attributes;
using ModaApp.Application.Features.Products.Commands;
using ModaApp.Application.Features.Products.Queries;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Enums;
using ModaApp.WebFramework.Api;
using Microsoft.AspNetCore.Mvc;

namespace ModaApp.Api.Controllers.V1.Admin;

/// <summary>
/// مدیریت محصولات (ادمین)
/// </summary>
[ApiVersion("1")]
[ControllerInfo(PermissionType.Admin, PermissionType.Admin)]
public sealed class ProductController(ISender mediator) : BaseApiAdminController
{
    [HttpPost("get-all")]
    public async Task<ApiResult<PagedResult<GetAllProductResponse>>> GetAll(GetAllProductRequest request)
        => await mediator.Send(request);

    [HttpPost("get")]
    public async Task<ApiResult<GetProductResponse?>> Get(GetProductRequest request)
        => await mediator.Send(request);

    [HttpPost("create")]
    public async Task<ApiResult<CreateProductResponse>> Create(CreateProductRequest request)
        => await mediator.Send(request);

    [HttpPut("update")]
    public async Task<ApiResult> Update(UpdateProductRequest request)
        => await mediator.Send(request);

    [HttpDelete("delete")]
    public async Task<ApiResult> Delete(DeleteProductRequest request)
        => await mediator.Send(request);
}
