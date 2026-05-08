using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.ProductSizes;
using ModaApp.Domain.Entities;

namespace ModaApp.Domain.Repositories;

public interface IProductSizeRepository
{
    Task<PagedResult<ProductSize>> GetAllAsync(GetAllProductSizeRequestDto request);
    void Add(ProductSize entity);
    void Delete(ProductSize entity);
    ValueTask<ProductSize?> FindAsync(int id);
    Task<ProductSize?> GetAsNoTrackingAsync(int id);
    Task<bool> AnyAsync(Expression<Func<ProductSize, bool>> expression, CancellationToken cancellationToken = default);
    Task<bool> HasVariantsAsync(int productSizeId, CancellationToken cancellationToken = default);
}
