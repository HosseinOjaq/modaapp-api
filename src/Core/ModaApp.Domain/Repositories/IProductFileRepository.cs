using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.ProductFiles;
using ModaApp.Domain.Entities;

namespace ModaApp.Domain.Repositories;

public interface IProductFileRepository
{
    Task<PagedResult<ProductFile>> GetAllAsync(GetAllProductFileRequestDto request);
    ValueTask<ProductFile?> FindAsync(int id);
    Task<ProductFile?> GetAsNoTrackingAsync(int id);
    void Add(ProductFile entity);
    void Delete(ProductFile entity);
    Task<bool> AnyAsync(Expression<Func<ProductFile, bool>> expression, CancellationToken cancellationToken = default);
}
