using System.Linq.Expressions;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Dtos.Brands;
using ModaApp.Domain.Dtos.Pagination;

namespace ModaApp.Domain.Repositories;

public interface IBrandRepository
{
    Task<PagedResult<Brand>> GetAllAsync(GetAllBrandRequestDto request);
    void Add(Brand brand);
    void Delete(Brand brand);
    ValueTask<Brand?> FindAsync(int id);
    Task<Brand?> GetAsNoTrackingAsync(int id);
    Task<bool> AnyAsync(Expression<Func<Brand, bool>> expression, CancellationToken cancellationToken = default);
    Task<bool> HasProductsAsync(int brandId, CancellationToken cancellationToken = default);
}
