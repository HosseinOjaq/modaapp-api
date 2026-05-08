using Asp.Versioning;
using MediatR;
using ModaApp.Api.Attributes;
using ModaApp.Application.Features.Discounts.Queries;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.WebFramework.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ModaApp.Api.Controllers.V1.Shop;

/// <summary>
/// تخفیف‌ها — ویترین فروشگاه (بدون نیاز به ورود). برای فقط تخفیف‌های فعال در بدنهٔ get-all مقدار isActive را true بفرستید.
/// </summary>
[ApiVersion("1")]
[NoPermission]
[AllowAnonymous]
public sealed class DiscountsController(ISender mediator) : BaseApiController
{
    [HttpPost("get-all")]
    public async Task<ApiResult<PagedResult<GetAllDiscountResponse>>> GetAll(GetAllDiscountRequest request)
        => await mediator.Send(request);

    [HttpPost("get")]
    public async Task<ApiResult<GetDiscountResponse?>> Get(GetDiscountRequest request)
        => await mediator.Send(request);
}
