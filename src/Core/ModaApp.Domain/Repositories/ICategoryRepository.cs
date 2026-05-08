using System.Linq.Expressions;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Dtos.Categories;
using ModaApp.Domain.Dtos.Pagination;

namespace ModaApp.Domain.Repositories;

public interface ICategoryRepository
{
    Task<PagedResult<Category>> GetAllAsync(GetAllCategoryRequestDto request);
    void Add(Category category);
    void Delete(Category category);
    ValueTask<Category?> FindAsync(int id);
    Task<Category?> GetAsNoTrackingAsync(int id);
    Task<bool> AnyAsync(Expression<Func<Category, bool>> expression, CancellationToken cancellationToken = default);
    Task<bool> AnyChildAsync(int parentId, CancellationToken cancellationToken = default);
    Task<bool> HasDependenciesAsync(int categoryId, CancellationToken cancellationToken = default);
}
