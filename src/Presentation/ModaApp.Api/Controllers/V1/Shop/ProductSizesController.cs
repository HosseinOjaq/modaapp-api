using Asp.Versioning;
using MediatR;
using ModaApp.Api.Attributes;
using ModaApp.Application.Features.ProductSizes.Queries;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.WebFramework.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ModaApp.Api.Controllers.V1.Shop;

/// <summary>
/// سایزهای محصول — ویترین فروشگاه (بدون نیاز به ورود)
/// </summary>
[ApiVersion("1")]
[NoPermission]
[AllowAnonymous]
public sealed class ProductSizesController(ISender mediator) : BaseApiController
{
    [HttpPost("get-all")]
    public async Task<ApiResult<PagedResult<GetAllProductSizeResponse>>> GetAll(GetAllProductSizeRequest request)
        => await mediator.Send(request);

    [HttpPost("get")]
    public async Task<ApiResult<GetProductSizeResponse?>> Get(GetProductSizeRequest request)
        => await mediator.Send(request);
}
