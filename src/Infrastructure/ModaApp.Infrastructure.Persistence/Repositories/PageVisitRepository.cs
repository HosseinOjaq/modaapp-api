using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.PageVisits;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using ModaApp.Infrastructure.Persistence.Extensions;

namespace ModaApp.Infrastructure.Persistence.Repositories;

public class PageVisitRepository(ModaAppDbContext context) : IPageVisitRepository
{
    public async Task<PagedResult<PageVisit>> GetAllAsync(GetAllPageVisitRequestDto request)
    {
        var query = context.PageVisits.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.PageUrl))
            query = query.Where(x => x.PageUrl != null && x.PageUrl.Contains(request.PageUrl));

        if (request.FromDate.HasValue)
            query = query.Where(x => x.VisitDate >= request.FromDate.Value);

        if (request.ToDate.HasValue)
            query = query.Where(x => x.VisitDate <= request.ToDate.Value);

        return await query
            .AsNoTracking()
            .OrderByDescending(x => x.VisitDate)
            .ToPagedAsync(request.Pagination);
    }

    public async ValueTask<PageVisit?> FindAsync(int id)
        => await context.PageVisits.FindAsync(id);

    public void Add(PageVisit entity) => context.PageVisits.Add(entity);

    public void Delete(PageVisit entity) => context.PageVisits.Remove(entity);

    public async Task<PageVisit?> GetAsNoTrackingAsync(int id)
        => await context.PageVisits.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<bool> AnyAsync(Expression<Func<PageVisit, bool>> expression, CancellationToken cancellationToken = default)
        => await context.PageVisits.AnyAsync(expression, cancellationToken);
}
