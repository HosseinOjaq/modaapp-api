using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.ShoppingItems;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using ModaApp.Infrastructure.Persistence.Extensions;

namespace ModaApp.Infrastructure.Persistence.Repositories;

public class ShoppingItemRepository(ModaAppDbContext context) : IShoppingItemRepository
{
    public async Task<PagedResult<ShoppingItem>> GetAllAsync(GetAllShoppingItemRequestDto request)
    {
        var query = context.ShoppingItem.AsQueryable();

        if (request.UserId.HasValue)
            query = query.Where(x => x.UserId == request.UserId.Value);

        if (request.ProductId.HasValue)
            query = query.Where(x => x.ProductId == request.ProductId.Value);

        return await query
            .AsNoTracking()
            .OrderByDescending(x => x.Created_At)
            .ToPagedAsync(request.Pagination);
    }

    public async Task<List<ShoppingItem>> ListTrackedWithVariantsByUserIdAsync(int userId, CancellationToken cancellationToken = default)
        => await context.ShoppingItem
            .Include(x => x.ProductVariant)
            .Include(x => x.Product)
            .Where(x => x.UserId == userId)
            .OrderBy(x => x.Id)
            .ToListAsync(cancellationToken);

    public async Task<ShoppingItem?> FindTrackedByUserAndVariantAsync(int userId, int productVariantId, CancellationToken cancellationToken = default)
        => await context.ShoppingItem
            .FirstOrDefaultAsync(x => x.UserId == userId && x.ProductVariantId == productVariantId, cancellationToken);

    public async Task ClearTrackedCartAsync(int userId, CancellationToken cancellationToken = default)
    {
        var items = await context.ShoppingItem.Where(x => x.UserId == userId).ToListAsync(cancellationToken);
        context.ShoppingItem.RemoveRange(items);
    }

    public async ValueTask<ShoppingItem?> FindAsync(int id)
        => await context.ShoppingItem.FindAsync(id);

    public void Add(ShoppingItem entity) => context.ShoppingItem.Add(entity);

    public void Delete(ShoppingItem entity) => context.ShoppingItem.Remove(entity);

    public async Task<ShoppingItem?> GetAsNoTrackingAsync(int id)
        => await context.ShoppingItem.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<bool> AnyAsync(Expression<Func<ShoppingItem, bool>> expression, CancellationToken cancellationToken = default)
        => await context.ShoppingItem.AnyAsync(expression, cancellationToken);
}
