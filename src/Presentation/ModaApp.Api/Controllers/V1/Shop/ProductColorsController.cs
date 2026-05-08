using Asp.Versioning;
using MediatR;
using ModaApp.Api.Attributes;
using ModaApp.Application.Features.ProductColors.Queries;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.WebFramework.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ModaApp.Api.Controllers.V1.Shop;

/// <summary>
/// رنگ‌های محصول — ویترین فروشگاه (بدون نیاز به ورود)
/// </summary>
[ApiVersion("1")]
[NoPermission]
[AllowAnonymous]
public sealed class ProductColorsController(ISender mediator) : BaseApiController
{
    [HttpPost("get-all")]
    public async Task<ApiResult<PagedResult<GetAllProductColorResponse>>> GetAll(GetAllProductColorRequest request)
        => await mediator.Send(request);

    [HttpPost("get")]
    public async Task<ApiResult<GetProductColorResponse?>> Get(GetProductColorRequest request)
        => await mediator.Send(request);
}
