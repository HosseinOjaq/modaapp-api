using Asp.Versioning;
using MediatR;
using ModaApp.Api.Attributes;
using ModaApp.Application.Features.Brands.Queries;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.WebFramework.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ModaApp.Api.Controllers.V1.Shop;

/// <summary>
/// برندها — ویترین فروشگاه (بدون نیاز به ورود)
/// </summary>
[ApiVersion("1")]
[NoPermission]
[AllowAnonymous]
public sealed class BrandsController(ISender mediator) : BaseApiController
{
    [HttpPost("get-all")]
    public async Task<ApiResult<PagedResult<GetAllBrandResponse>>> GetAll(GetAllBrandRequest request)
        => await mediator.Send(request);

    [HttpPost("get")]
    public async Task<ApiResult<GetBrandResponse?>> Get(GetBrandRequest request)
        => await mediator.Send(request);
}
