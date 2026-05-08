using Asp.Versioning;
using MediatR;
using ModaApp.Api.Attributes;
using ModaApp.Application.Features.Checkout.Commands;
using ModaApp.Application.Features.Checkout.Queries;
using ModaApp.Application.Features.ShoppingItems.Commands;
using ModaApp.Common.Enums;
using ModaApp.Common.Extensions;
using ModaApp.Common.Models;
using ModaApp.WebFramework.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ModaApp.Api.Controllers.V1.Shop;

/// <summary>سبد و ثبت سفارش — نیاز به ورود کاربر.</summary>
[ApiVersion("1")]
[Authorize]
[NoPermission]
public sealed class CartController(ISender mediator) : BaseApiController
{
    [HttpPost("items")]
    public async Task<ApiResult<UpsertCartItemResponse>> UpsertItem([FromBody] CartUpsertBody body)
    {
        if (RequireUserId() is not int userId)
            return UnauthorizedUpsert();

        return await mediator.Send(new UpsertCartItemRequest
        {
            UserId = userId,
            ProductVariantId = body.ProductVariantId,
            Quantity = body.Quantity
        });
    }

    [HttpDelete("items/{shoppingItemId:int}")]
    public async Task<ApiResult> RemoveItem([FromRoute] int shoppingItemId)
    {
        if (RequireUserId() is not int userId)
            return UnauthorizedVoid();

        return await mediator.Send(new RemoveCartLineRequest { UserId = userId, ShoppingItemId = shoppingItemId });
    }

    [HttpPost("summary")]
    public async Task<ApiResult<GetCartSummaryResponse>> Summary()
    {
        if (RequireUserId() is not int userId)
            return UnauthorizedSummary();

        return await mediator.Send(new GetCartSummaryRequest { UserId = userId });
    }

    [HttpPost("checkout")]
    public async Task<ApiResult<PlaceOrderFromCartResponse>> Checkout([FromBody] CartCheckoutBody? body)
    {
        if (RequireUserId() is not int userId)
            return UnauthorizedCheckout();

        return await mediator.Send(new PlaceOrderFromCartRequest
        {
            UserId = userId,
            IsFinaly = body?.IsFinaly ?? false
        });
    }

    private static readonly ErrorModel UnauthorizedMessage =
        ErrorModel.Create("Unauthorized", OperationStatusCode.UnAuthorized.ToDisplay());

    private int? RequireUserId()
    {
        var id = User.Identity?.GetUserId<int>();
        return id is > 0 ? id : null;
    }

    private static ApiResult<UpsertCartItemResponse> UnauthorizedUpsert()
        => new(false, OperationStatusCode.UnAuthorized, default, UnauthorizedMessage);

    private static ApiResult UnauthorizedVoid()
        => new(false, OperationStatusCode.UnAuthorized, UnauthorizedMessage);

    private static ApiResult<GetCartSummaryResponse> UnauthorizedSummary()
        => new(false, OperationStatusCode.UnAuthorized, default, UnauthorizedMessage);

    private static ApiResult<PlaceOrderFromCartResponse> UnauthorizedCheckout()
        => new(false, OperationStatusCode.UnAuthorized, default, UnauthorizedMessage);
}

public sealed class CartUpsertBody
{
    public int ProductVariantId { get; set; }
    public int Quantity { get; set; }
}

public sealed class CartCheckoutBody
{
    public bool IsFinaly { get; set; }
}
