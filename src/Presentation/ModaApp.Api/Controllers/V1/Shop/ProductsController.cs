using Asp.Versioning;
using MediatR;
using ModaApp.Api.Attributes;
using ModaApp.Application.Features.Products.Queries;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.WebFramework.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ModaApp.Api.Controllers.V1.Shop;

/// <summary>
/// محصولات — ویترین فروشگاه (بدون نیاز به ورود). برای فقط محصولات فعال در بدنهٔ get-all مقدار active را true بفرستید.
/// </summary>
[ApiVersion("1")]
[NoPermission]
[AllowAnonymous]
public sealed class ProductsController(ISender mediator) : BaseApiController
{
    [HttpPost("get-all")]
    public async Task<ApiResult<PagedResult<GetAllProductResponse>>> GetAll(GetAllProductRequest request)
        => await mediator.Send(request);

    [HttpPost("get")]
    public async Task<ApiResult<GetProductResponse?>> Get(GetProductRequest request)
        => await mediator.Send(request);
}
