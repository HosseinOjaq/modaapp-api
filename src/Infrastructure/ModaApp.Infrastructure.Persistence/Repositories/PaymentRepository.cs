using System.Linq.Expressions;
using ModaApp.Domain.Enums;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.Payments;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using ModaApp.Infrastructure.Persistence.Extensions;

namespace ModaApp.Infrastructure.Persistence.Repositories;

public class PaymentRepository(ModaAppDbContext context) : IPaymentRepository
{
    public async Task<PagedResult<Payment>> GetAllAsync(GetAllPaymentRequestDto request)
    {
        var query = context.Payment.AsQueryable();

        if (request.OrderId.HasValue)
            query = query.Where(x => x.OrderId == request.OrderId.Value);

        if (request.Status.HasValue)
            query = query.Where(x => x.Status == request.Status.Value);

        return await query
            .AsNoTracking()
            .OrderByDescending(x => x.Date)
            .ToPagedAsync(request.Pagination);
    }

    public async ValueTask<Payment?> FindAsync(int id)
        => await context.Payment.FindAsync(id);

    public void Add(Payment entity) => context.Payment.Add(entity);

    public void Delete(Payment entity) => context.Payment.Remove(entity);

    public async Task<Payment?> GetAsNoTrackingAsync(int id)
        => await context.Payment.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<bool> AnyAsync(Expression<Func<Payment, bool>> expression, CancellationToken cancellationToken = default)
        => await context.Payment.AnyAsync(expression, cancellationToken);

    public async Task<List<Payment>> ListByOrderIdAsync(int orderId, CancellationToken cancellationToken = default)
        => await context.Payment.Where(x => x.OrderId == orderId).ToListAsync(cancellationToken);

    public async Task<bool> OrderHasCompletedPaymentAsync(int orderId, CancellationToken cancellationToken = default)
        => await context.Payment.AnyAsync(
            p => p.OrderId == orderId && p.Status == PaymentStatus.Finally,
            cancellationToken);
}
