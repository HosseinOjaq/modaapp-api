using System.Collections.Generic;
using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Discounts;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Enums;

namespace ModaApp.Domain.Repositories;

public interface IDiscountRepository
{
    Task<PagedResult<Discount>> GetAllAsync(GetAllDiscountRequestDto request);
    void Add(Discount discount);
    void Delete(Discount discount);
    ValueTask<Discount?> FindAsync(int id);
    Task<Discount?> GetAsNoTrackingAsync(int id);
    Task<Discount?> GetAsNoTrackingWithTargetsAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> AnyAsync(Expression<Func<Discount, bool>> expression, CancellationToken cancellationToken = default);
    Task<bool> ExistsActiveSameTargetAsync(
        DiscountTargetType targetType,
        int? productId,
        int? userId,
        int? categoryId,
        int? productSizeId,
        int? productColorId,
        int? excludingDiscountId,
        CancellationToken cancellationToken = default);

    /// <summary>تخفیف‌های فعال مرتبط با کاربر یا محصولات/دسته‌های موجود در سبد.</summary>
    Task<IReadOnlyList<Discount>> GetActiveForCartAsync(
        int userId,
        IReadOnlyCollection<int> productIds,
        IReadOnlyCollection<int> categoryIds,
        CancellationToken cancellationToken = default);
}
