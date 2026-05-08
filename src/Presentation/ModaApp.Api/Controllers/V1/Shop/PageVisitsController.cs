using Asp.Versioning;
using MediatR;
using ModaApp.Api.Attributes;
using ModaApp.Application.Features.PageVisits.Commands;
using ModaApp.WebFramework.Api;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace ModaApp.Api.Controllers.V1.Shop;

/// <summary>ثبت بازدید صفحه — بدون ورود (آنالیتیک سبک).</summary>
[ApiVersion("1")]
[NoPermission]
[AllowAnonymous]
public sealed class PageVisitsController(ISender mediator) : BaseApiController
{
    [HttpPost("create")]
    public async Task<ApiResult<CreatePageVisitResponse>> Create(CreatePageVisitRequest request)
        => await mediator.Send(request);
}
