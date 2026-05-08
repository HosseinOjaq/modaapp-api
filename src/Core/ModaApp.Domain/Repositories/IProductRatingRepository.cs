using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.ProductRatings;
using ModaApp.Domain.Entities;

namespace ModaApp.Domain.Repositories;

public interface IProductRatingRepository
{
    Task<PagedResult<ProductRating>> GetAllAsync(GetAllProductRatingRequestDto request);
    ValueTask<ProductRating?> FindAsync(int id);
    Task<ProductRating?> GetAsNoTrackingAsync(int id);
    void Add(ProductRating entity);
    void Delete(ProductRating entity);
    Task<bool> AnyAsync(Expression<Func<ProductRating, bool>> expression, CancellationToken cancellationToken = default);
}
