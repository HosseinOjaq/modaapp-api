using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.ProductColors;
using ModaApp.Domain.Entities;

namespace ModaApp.Domain.Repositories;

public interface IProductColorRepository
{
    Task<PagedResult<ProductColor>> GetAllAsync(GetAllProductColorRequestDto request);
    void Add(ProductColor entity);
    void Delete(ProductColor entity);
    ValueTask<ProductColor?> FindAsync(int id);
    Task<ProductColor?> GetAsNoTrackingAsync(int id);
    Task<bool> AnyAsync(Expression<Func<ProductColor, bool>> expression, CancellationToken cancellationToken = default);
    Task<bool> HasVariantsAsync(int productColorId, CancellationToken cancellationToken = default);
}
