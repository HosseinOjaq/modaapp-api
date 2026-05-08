using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.ProductLikes;
using ModaApp.Domain.Entities;

namespace ModaApp.Domain.Repositories;

public interface IProductLikeRepository
{
    Task<PagedResult<ProductLike>> GetAllAsync(GetAllProductLikeRequestDto request);
    ValueTask<ProductLike?> FindAsync(int id);
    Task<ProductLike?> GetAsNoTrackingAsync(int id);
    void Add(ProductLike entity);
    void Delete(ProductLike entity);
    Task<bool> AnyAsync(Expression<Func<ProductLike, bool>> expression, CancellationToken cancellationToken = default);
}
