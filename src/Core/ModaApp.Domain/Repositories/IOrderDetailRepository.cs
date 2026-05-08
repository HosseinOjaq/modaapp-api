using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.OrderDetails;
using ModaApp.Domain.Entities;

namespace ModaApp.Domain.Repositories;

public interface IOrderDetailRepository
{
    Task<PagedResult<OrderDetail>> GetAllAsync(GetAllOrderDetailRequestDto request);
    ValueTask<OrderDetail?> FindAsync(int id);
    Task<OrderDetail?> GetAsNoTrackingAsync(int id);
    void Add(OrderDetail entity);
    void Delete(OrderDetail entity);
    Task<bool> AnyAsync(Expression<Func<OrderDetail, bool>> expression, CancellationToken cancellationToken = default);
    Task<List<OrderDetail>> ListByOrderIdAsync(int orderId, CancellationToken cancellationToken = default);
}
