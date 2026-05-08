using Asp.Versioning;
using MediatR;
using ModaApp.Api.Attributes;
using ModaApp.Application.Features.ProductLikes.Commands;
using ModaApp.Application.Features.ProductLikes.Queries;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Enums;
using ModaApp.WebFramework.Api;
using Microsoft.AspNetCore.Mvc;

namespace ModaApp.Api.Controllers.V1.Admin;

[ApiVersion("1")]
[ControllerInfo(PermissionType.Admin, PermissionType.Admin)]
public sealed class ProductLikeController(ISender mediator) : BaseApiAdminController
{
    [HttpPost("get-all")]
    public async Task<ApiResult<PagedResult<GetAllProductLikeResponse>>> GetAll(GetAllProductLikeRequest request)
        => await mediator.Send(request);

    [HttpPost("get")]
    public async Task<ApiResult<GetProductLikeResponse?>> Get(GetProductLikeRequest request)
        => await mediator.Send(request);

    [HttpPost("create")]
    public async Task<ApiResult<CreateProductLikeResponse>> Create(CreateProductLikeRequest request)
        => await mediator.Send(request);

    [HttpDelete("delete")]
    public async Task<ApiResult> Delete(DeleteProductLikeRequest request)
        => await mediator.Send(request);
}
