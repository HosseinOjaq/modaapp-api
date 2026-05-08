using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.Payments;
using ModaApp.Domain.Entities;

namespace ModaApp.Domain.Repositories;

public interface IPaymentRepository
{
    Task<PagedResult<Payment>> GetAllAsync(GetAllPaymentRequestDto request);
    ValueTask<Payment?> FindAsync(int id);
    Task<Payment?> GetAsNoTrackingAsync(int id);
    void Add(Payment entity);
    void Delete(Payment entity);
    Task<bool> AnyAsync(Expression<Func<Payment, bool>> expression, CancellationToken cancellationToken = default);
    Task<List<Payment>> ListByOrderIdAsync(int orderId, CancellationToken cancellationToken = default);
    Task<bool> OrderHasCompletedPaymentAsync(int orderId, CancellationToken cancellationToken = default);
}
