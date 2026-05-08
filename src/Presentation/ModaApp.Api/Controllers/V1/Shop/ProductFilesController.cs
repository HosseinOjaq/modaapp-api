using Asp.Versioning;
using MediatR;
using ModaApp.Api.Attributes;
using ModaApp.Application.Features.ProductFiles.Queries;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.WebFramework.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ModaApp.Api.Controllers.V1.Shop;

/// <summary>گالری تصاویر محصول — خواندنی برای ویترین.</summary>
[ApiVersion("1")]
[NoPermission]
[AllowAnonymous]
public sealed class ProductFilesController(ISender mediator) : BaseApiController
{
    [HttpPost("get-all")]
    public async Task<ApiResult<PagedResult<GetAllProductFileResponse>>> GetAll(GetAllProductFileRequest request)
        => await mediator.Send(request);

    [HttpPost("get")]
    public async Task<ApiResult<GetProductFileResponse?>> Get(GetProductFileRequest request)
        => await mediator.Send(request);
}
