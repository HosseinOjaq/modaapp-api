using Asp.Versioning;
using MediatR;
using ModaApp.Api.Attributes;
using ModaApp.Application.Features.Orders.Commands;
using ModaApp.Common.Enums;
using ModaApp.Common.Extensions;
using ModaApp.Common.Models;
using ModaApp.WebFramework.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ModaApp.Api.Controllers.V1.Shop;

/// <summary>سفارش‌های کاربر (لغو توسط خریدار).</summary>
[ApiVersion("1")]
[Authorize]
[NoPermission]
public sealed class OrdersController(ISender mediator) : BaseApiController
{
    [HttpPost("cancel")]
    public async Task<ApiResult> Cancel([FromBody] CancelMyOrderBody body)
    {
        if (RequireUserId() is not int userId)
            return UnauthorizedVoid();

        return await mediator.Send(new CancelOrderRequest
        {
            OrderId = body.OrderId,
            Kind = OrderCancellationKind.ByCustomer,
            CustomerUserId = userId,
            Reason = body.Reason
        });
    }

    private static readonly ErrorModel UnauthorizedMessage =
        ErrorModel.Create("Unauthorized", OperationStatusCode.UnAuthorized.ToDisplay());

    private int? RequireUserId()
    {
        var id = User.Identity?.GetUserId<int>();
        return id is > 0 ? id : null;
    }

    private static ApiResult UnauthorizedVoid()
        => new(false, OperationStatusCode.UnAuthorized, UnauthorizedMessage);
}

public sealed class CancelMyOrderBody
{
    public int OrderId { get; set; }
    /// <summary>توضیح اختیاری توسط مشتری.</summary>
    public string? Reason { get; set; }
}
