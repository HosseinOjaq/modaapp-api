using Asp.Versioning;
using MediatR;
using ModaApp.Api.Attributes;
using ModaApp.Application.Features.Orders.Commands;
using ModaApp.Application.Features.Orders.Queries;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Enums;
using ModaApp.WebFramework.Api;
using Microsoft.AspNetCore.Mvc;

namespace ModaApp.Api.Controllers.V1.Admin;

[ApiVersion("1")]
[ControllerInfo(PermissionType.Admin, PermissionType.Admin)]
public sealed class OrderController(ISender mediator) : BaseApiAdminController
{
    [HttpPost("get-all")]
    public async Task<ApiResult<PagedResult<GetAllOrderResponse>>> GetAll(GetAllOrderRequest request)
        => await mediator.Send(request);

    [HttpPost("get")]
    public async Task<ApiResult<GetOrderResponse?>> Get(GetOrderRequest request)
        => await mediator.Send(request);

    [HttpPost("create")]
    public async Task<ApiResult<CreateOrderResponse>> Create(CreateOrderRequest request)
        => await mediator.Send(request);

    [HttpPut("update")]
    public async Task<ApiResult> Update(UpdateOrderRequest request)
        => await mediator.Send(request);

    [HttpDelete("delete")]
    public async Task<ApiResult> Delete(DeleteOrderRequest request)
        => await mediator.Send(request);

    [HttpPut("cancel")]
    public async Task<ApiResult> Cancel([FromBody] CancelOrderAdminBody body)
        => await mediator.Send(new CancelOrderRequest
        {
            OrderId = body.OrderId,
            Kind = OrderCancellationKind.ByAdmin,
            Reason = body.Reason
        });
}

public sealed class CancelOrderAdminBody
{
    public int OrderId { get; set; }
    public string? Reason { get; set; }
}
