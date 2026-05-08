using Asp.Versioning;
using MediatR;
using ModaApp.Api.Attributes;
using ModaApp.Application.Features.ShoppingItems.Commands;
using ModaApp.Application.Features.ShoppingItems.Queries;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Enums;
using ModaApp.WebFramework.Api;
using Microsoft.AspNetCore.Mvc;

namespace ModaApp.Api.Controllers.V1.Admin;

[ApiVersion("1")]
[ControllerInfo(PermissionType.Admin, PermissionType.Admin)]
public sealed class ShoppingItemController(ISender mediator) : BaseApiAdminController
{
    [HttpPost("get-all")]
    public async Task<ApiResult<PagedResult<GetAllShoppingItemResponse>>> GetAll(GetAllShoppingItemRequest request)
        => await mediator.Send(request);

    [HttpPost("get")]
    public async Task<ApiResult<GetShoppingItemResponse?>> Get(GetShoppingItemRequest request)
        => await mediator.Send(request);

    [HttpPost("upsert")]
    public async Task<ApiResult<UpsertCartItemResponse>> Upsert(UpsertCartItemRequest request)
        => await mediator.Send(request);

    [HttpDelete("delete")]
    public async Task<ApiResult> Delete(DeleteShoppingItemRequest request)
        => await mediator.Send(request);
}
