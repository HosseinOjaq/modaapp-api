using Asp.Versioning;
using MediatR;
using ModaApp.Api.Attributes;
using ModaApp.Application.Features.ProductRatings.Queries;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.WebFramework.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ModaApp.Api.Controllers.V1.Shop;

/// <summary>امتیازهای محصول — فقط مشاهده در ویترین.</summary>
[ApiVersion("1")]
[NoPermission]
[AllowAnonymous]
public sealed class ProductRatingsController(ISender mediator) : BaseApiController
{
    [HttpPost("get-all")]
    public async Task<ApiResult<PagedResult<GetAllProductRatingResponse>>> GetAll(GetAllProductRatingRequest request)
        => await mediator.Send(request);

    [HttpPost("get")]
    public async Task<ApiResult<GetProductRatingResponse?>> Get(GetProductRatingRequest request)
        => await mediator.Send(request);
}
