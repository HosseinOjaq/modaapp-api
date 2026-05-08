using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.Orders;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using ModaApp.Infrastructure.Persistence.Extensions;

namespace ModaApp.Infrastructure.Persistence.Repositories;

public class OrderRepository(ModaAppDbContext context) : IOrderRepository
{
    public async Task<PagedResult<Order>> GetAllAsync(GetAllOrderRequestDto request)
    {
        var query = context.Order.AsQueryable();

        if (request.UserId.HasValue)
            query = query.Where(x => x.UserId == request.UserId.Value);

        if (request.IsFinaly.HasValue)
            query = query.Where(x => x.IsFinaly == request.IsFinaly.Value);

        if (request.Code.HasValue)
            query = query.Where(x => x.Code == request.Code.Value);

        if (request.IsCancelled.HasValue)
            query = query.Where(x => x.IsCancelled == request.IsCancelled.Value);

        return await query
            .AsNoTracking()
            .OrderByDescending(x => x.CreateDate)
            .ToPagedAsync(request.Pagination);
    }

    public async ValueTask<Order?> FindAsync(int id)
        => await context.Order.FindAsync(id);

    public void Add(Order entity) => context.Order.Add(entity);

    public void Delete(Order entity) => context.Order.Remove(entity);

    public async Task<Order?> GetAsNoTrackingAsync(int id)
        => await context.Order.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<bool> AnyAsync(Expression<Func<Order, bool>> expression, CancellationToken cancellationToken = default)
        => await context.Order.AnyAsync(expression, cancellationToken);

    public async Task<int> ReserveNextOrderCodeAsync(CancellationToken cancellationToken = default)
    {
        if (!await context.Order.AnyAsync(cancellationToken))
            return 1000;

        return await context.Order.MaxAsync(o => o.Code, cancellationToken) + 1;
    }
}
