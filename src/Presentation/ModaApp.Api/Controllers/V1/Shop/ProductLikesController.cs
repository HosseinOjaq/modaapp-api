using Asp.Versioning;
using MediatR;
using ModaApp.Api.Attributes;
using ModaApp.Application.Features.ProductLikes.Queries;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.WebFramework.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ModaApp.Api.Controllers.V1.Shop;

/// <summary>پسندهای محصول — فقط مشاهده در ویترین.</summary>
[ApiVersion("1")]
[NoPermission]
[AllowAnonymous]
public sealed class ProductLikesController(ISender mediator) : BaseApiController
{
    [HttpPost("get-all")]
    public async Task<ApiResult<PagedResult<GetAllProductLikeResponse>>> GetAll(GetAllProductLikeRequest request)
        => await mediator.Send(request);

    [HttpPost("get")]
    public async Task<ApiResult<GetProductLikeResponse?>> Get(GetProductLikeRequest request)
        => await mediator.Send(request);
}
