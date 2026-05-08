using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.Orders;
using ModaApp.Domain.Entities;

namespace ModaApp.Domain.Repositories;

public interface IOrderRepository
{
    Task<PagedResult<Order>> GetAllAsync(GetAllOrderRequestDto request);
    ValueTask<Order?> FindAsync(int id);
    Task<Order?> GetAsNoTrackingAsync(int id);
    void Add(Order entity);
    void Delete(Order entity);
    Task<bool> AnyAsync(Expression<Func<Order, bool>> expression, CancellationToken cancellationToken = default);
    Task<int> ReserveNextOrderCodeAsync(CancellationToken cancellationToken = default);
}
