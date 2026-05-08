using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.OrderDetails;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using ModaApp.Infrastructure.Persistence.Extensions;

namespace ModaApp.Infrastructure.Persistence.Repositories;

public class OrderDetailRepository(ModaAppDbContext context) : IOrderDetailRepository
{
    public async Task<PagedResult<OrderDetail>> GetAllAsync(GetAllOrderDetailRequestDto request)
    {
        var query = context.OrderDetail.AsQueryable();

        if (request.OrderId.HasValue)
            query = query.Where(x => x.OrderId == request.OrderId.Value);

        if (request.ProductId.HasValue)
            query = query.Where(x => x.ProductId == request.ProductId.Value);

        return await query
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .ToPagedAsync(request.Pagination);
    }

    public async ValueTask<OrderDetail?> FindAsync(int id)
        => await context.OrderDetail.FindAsync(id);

    public void Add(OrderDetail entity) => context.OrderDetail.Add(entity);

    public void Delete(OrderDetail entity) => context.OrderDetail.Remove(entity);

    public async Task<OrderDetail?> GetAsNoTrackingAsync(int id)
        => await context.OrderDetail.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<bool> AnyAsync(Expression<Func<OrderDetail, bool>> expression, CancellationToken cancellationToken = default)
        => await context.OrderDetail.AnyAsync(expression, cancellationToken);

    public async Task<List<OrderDetail>> ListByOrderIdAsync(int orderId, CancellationToken cancellationToken = default)
        => await context.OrderDetail.Where(x => x.OrderId == orderId).ToListAsync(cancellationToken);
}
