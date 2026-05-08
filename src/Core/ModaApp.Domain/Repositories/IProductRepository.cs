using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.Products;
using ModaApp.Domain.Entities;

namespace ModaApp.Domain.Repositories;

public interface IProductRepository
{
    Task<PagedResult<Product>> GetAllAsync(GetAllProductRequestDto request);
    void Add(Product product);
    void Delete(Product product);
    ValueTask<Product?> FindAsync(int id);
    Task<Product?> GetAsNoTrackingAsync(int id);
    Task<bool> AnyAsync(Expression<Func<Product, bool>> expression, CancellationToken cancellationToken = default);
    Task<bool> HasDependenciesAsync(int productId, CancellationToken cancellationToken = default);
}
