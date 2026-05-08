using Asp.Versioning;
using MediatR;
using ModaApp.Api.Attributes;
using ModaApp.Application.Features.Categories.Queries;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.WebFramework.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ModaApp.Api.Controllers.V1.Shop;

/// <summary>
/// دسته‌بندی‌ها — ویترین فروشگاه (بدون نیاز به ورود)
/// </summary>
[ApiVersion("1")]
[NoPermission]
[AllowAnonymous]
public sealed class CategoriesController(ISender mediator) : BaseApiController
{
    [HttpPost("get-all")]
    public async Task<ApiResult<PagedResult<GetAllCategoryResponse>>> GetAll(GetAllCategoryRequest request)
        => await mediator.Send(request);

    [HttpPost("get")]
    public async Task<ApiResult<GetCategoryResponse?>> Get(GetCategoryRequest request)
        => await mediator.Send(request);
}
