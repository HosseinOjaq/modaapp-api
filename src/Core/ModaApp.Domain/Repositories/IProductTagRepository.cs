using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.ProductTags;
using ModaApp.Domain.Entities;

namespace ModaApp.Domain.Repositories;

public interface IProductTagRepository
{
    Task<PagedResult<ProductTags>> GetAllAsync(GetAllProductTagRequestDto request);
    ValueTask<ProductTags?> FindAsync(int id);
    Task<ProductTags?> GetAsNoTrackingAsync(int id);
    void Add(ProductTags entity);
    void Delete(ProductTags entity);
    Task<bool> AnyAsync(Expression<Func<ProductTags, bool>> expression, CancellationToken cancellationToken = default);
}
