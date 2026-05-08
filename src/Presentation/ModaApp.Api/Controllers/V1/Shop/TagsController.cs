using Asp.Versioning;
using MediatR;
using ModaApp.Api.Attributes;
using ModaApp.Application.Features.Tags.Queries;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.WebFramework.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ModaApp.Api.Controllers.V1.Shop;

/// <summary>
/// برچسب‌ها — ویترین فروشگاه (بدون نیاز به ورود)
/// </summary>
[ApiVersion("1")]
[NoPermission]
[AllowAnonymous]
public sealed class TagsController(ISender mediator) : BaseApiController
{
    [HttpPost("get-all")]
    public async Task<ApiResult<PagedResult<GetAllTagResponse>>> GetAll(GetAllTagRequest request)
        => await mediator.Send(request);

    [HttpPost("get")]
    public async Task<ApiResult<GetTagResponse?>> Get(GetTagRequest request)
        => await mediator.Send(request);
}
