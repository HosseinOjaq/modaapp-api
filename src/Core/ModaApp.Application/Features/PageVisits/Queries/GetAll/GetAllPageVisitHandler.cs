using ModaApp.Domain.Dtos.PageVisits;
using ModaApp.Domain.Repositories;

namespace ModaApp.Application.Features.PageVisits.Queries;

public sealed class GetAllPageVisitHandler(IPageVisitRepository repository)
    : IRequestHandler<GetAllPageVisitRequest, OperationResult<PagedResult<GetAllPageVisitResponse>>>
{
    public async Task<OperationResult<PagedResult<GetAllPageVisitResponse>>> Handle(GetAllPageVisitRequest request, CancellationToken cancellationToken)
    {
        var dto = new GetAllPageVisitRequestDto
        {
            PageUrl = request.PageUrl,
            FromDate = request.FromDate,
            ToDate = request.ToDate,
            Pagination = request.Pagination
        };
        var page = await repository.GetAllAsync(dto);
        var items = page.Items.Select(x => new GetAllPageVisitResponse
        {
            Id = x.Id,
            IPAddress = x.IPAddress,
            PageUrl = x.PageUrl,
            VisitDate = x.VisitDate
        }).ToList();

        return PagedResult<GetAllPageVisitResponse>.Create(items, page);
    }
}
