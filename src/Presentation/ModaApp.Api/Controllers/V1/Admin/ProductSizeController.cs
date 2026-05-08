using Asp.Versioning;
using MediatR;
using ModaApp.Api.Attributes;
using ModaApp.Application.Features.ProductSizes.Commands;
using ModaApp.Application.Features.ProductSizes.Queries;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Enums;
using ModaApp.WebFramework.Api;
using Microsoft.AspNetCore.Mvc;

namespace ModaApp.Api.Controllers.V1.Admin;

/// <summary>
/// مدیریت سایز محصول (ادمین)
/// </summary>
[ApiVersion("1")]
[ControllerInfo(PermissionType.Admin, PermissionType.Admin)]
public sealed class ProductSizeController(ISender mediator) : BaseApiAdminController
{
    [HttpPost("get-all")]
    public async Task<ApiResult<PagedResult<GetAllProductSizeResponse>>> GetAll(GetAllProductSizeRequest request)
        => await mediator.Send(request);

    [HttpPost("get")]
    public async Task<ApiResult<GetProductSizeResponse?>> Get(GetProductSizeRequest request)
        => await mediator.Send(request);

    [HttpPost("create")]
    public async Task<ApiResult<CreateProductSizeResponse>> Create(CreateProductSizeRequest request)
        => await mediator.Send(request);

    [HttpPut("update")]
    public async Task<ApiResult> Update(UpdateProductSizeRequest request)
        => await mediator.Send(request);

    [HttpDelete("delete")]
    public async Task<ApiResult> Delete(DeleteProductSizeRequest request)
        => await mediator.Send(request);
}
