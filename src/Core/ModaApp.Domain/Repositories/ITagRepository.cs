using System.Linq.Expressions;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Dtos.Tags;
using ModaApp.Domain.Dtos.Pagination;

namespace ModaApp.Domain.Repositories;

public interface ITagRepository
{
    Task<PagedResult<Tag>> GetAllAsync(GetAllTagRequestDto request);
    void Add(Tag tag);
    void Delete(Tag tag);
    ValueTask<Tag?> FindAsync(int id);
    Task<Tag?> GetAsNoTrackingAsync(int id);
    Task<bool> AnyAsync(Expression<Func<Tag, bool>> expression, CancellationToken cancellationToken = default);
    Task<bool> IsLinkedToProductsAsync(int tagId, CancellationToken cancellationToken = default);
}
