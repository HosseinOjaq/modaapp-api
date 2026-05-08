using Asp.Versioning;
using MediatR;
using ModaApp.Api.Attributes;
using ModaApp.Application.Features.ProductTags.Queries;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.WebFramework.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ModaApp.Api.Controllers.V1.Shop;

/// <summary>برچسب‌های هر محصول — ویترین.</summary>
[ApiVersion("1")]
[NoPermission]
[AllowAnonymous]
public sealed class ProductTagsController(ISender mediator) : BaseApiController
{
    [HttpPost("get-all")]
    public async Task<ApiResult<PagedResult<GetAllProductTagResponse>>> GetAll(GetAllProductTagRequest request)
        => await mediator.Send(request);

    [HttpPost("get")]
    public async Task<ApiResult<GetProductTagResponse?>> Get(GetProductTagRequest request)
        => await mediator.Send(request);
}
