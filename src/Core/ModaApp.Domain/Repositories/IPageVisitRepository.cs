using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.PageVisits;
using ModaApp.Domain.Entities;

namespace ModaApp.Domain.Repositories;

public interface IPageVisitRepository
{
    Task<PagedResult<PageVisit>> GetAllAsync(GetAllPageVisitRequestDto request);
    ValueTask<PageVisit?> FindAsync(int id);
    Task<PageVisit?> GetAsNoTrackingAsync(int id);
    void Add(PageVisit entity);
    void Delete(PageVisit entity);
    Task<bool> AnyAsync(Expression<Func<PageVisit, bool>> expression, CancellationToken cancellationToken = default);
}
