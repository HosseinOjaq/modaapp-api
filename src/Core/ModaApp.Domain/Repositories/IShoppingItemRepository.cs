using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.ShoppingItems;
using ModaApp.Domain.Entities;

namespace ModaApp.Domain.Repositories;

public interface IShoppingItemRepository
{
    Task<PagedResult<ShoppingItem>> GetAllAsync(GetAllShoppingItemRequestDto request);
    ValueTask<ShoppingItem?> FindAsync(int id);
    Task<ShoppingItem?> GetAsNoTrackingAsync(int id);
    void Add(ShoppingItem entity);
    void Delete(ShoppingItem entity);
    Task<bool> AnyAsync(Expression<Func<ShoppingItem, bool>> expression, CancellationToken cancellationToken = default);
    Task<List<ShoppingItem>> ListTrackedWithVariantsByUserIdAsync(int userId, CancellationToken cancellationToken = default);
    Task<ShoppingItem?> FindTrackedByUserAndVariantAsync(int userId, int productVariantId, CancellationToken cancellationToken = default);
    Task ClearTrackedCartAsync(int userId, CancellationToken cancellationToken = default);
}
