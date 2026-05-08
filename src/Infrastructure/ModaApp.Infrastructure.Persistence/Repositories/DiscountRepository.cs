using System.Collections.Generic;
using System.Linq;
using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Discounts;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Enums;
using ModaApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using ModaApp.Infrastructure.Persistence.Extensions;

namespace ModaApp.Infrastructure.Persistence.Repositories;

public class DiscountRepository(ModaAppDbContext context) : IDiscountRepository
{
    public async Task<PagedResult<Discount>> GetAllAsync(GetAllDiscountRequestDto request)
    {
        var query = context.Discount
            .Include(d => d.Product)
            .Include(d => d.User)
            .Include(d => d.Category)
            .Include(d => d.ProductSize)
            .Include(d => d.ProductColor)
            .AsQueryable();

        if (request.TargetType.HasValue)
            query = query.Where(x => x.TargetType == request.TargetType.Value);

        if (request.ProductId.HasValue)
            query = query.Where(x => x.ProductId == request.ProductId.Value);

        if (request.UserId.HasValue)
            query = query.Where(x => x.UserId == request.UserId.Value);

        if (request.CategoryId.HasValue)
            query = query.Where(x => x.CategoryId == request.CategoryId.Value);

        if (request.ProductSizeId.HasValue)
            query = query.Where(x => x.ProductSizeId == request.ProductSizeId.Value);

        if (request.ProductColorId.HasValue)
            query = query.Where(x => x.ProductColorId == request.ProductColorId.Value);

        if (request.ValueType.HasValue)
            query = query.Where(x => x.ValueType == request.ValueType.Value);

        if (request.IsActive.HasValue)
            query = query.Where(x => x.IsActive == request.IsActive.Value);

        return await query
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .ToPagedAsync(request.Pagination);
    }

    public async ValueTask<Discount?> FindAsync(int id)
        => await context.Discount.FindAsync(id);

    public void Add(Discount discount) => context.Discount.Add(discount);

    public void Delete(Discount discount) => context.Discount.Remove(discount);

    public async Task<Discount?> GetAsNoTrackingAsync(int id)
        => await context.Discount.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<Discount?> GetAsNoTrackingWithTargetsAsync(int id, CancellationToken cancellationToken = default)
        => await context.Discount
            .AsNoTracking()
            .Include(d => d.Product)
            .Include(d => d.User)
            .Include(d => d.Category)
            .Include(d => d.ProductSize)
            .Include(d => d.ProductColor)
            .FirstOrDefaultAsync(d => d.Id == id, cancellationToken);

    public async Task<bool> AnyAsync(Expression<Func<Discount, bool>> expression, CancellationToken cancellationToken = default)
        => await context.Discount.AnyAsync(expression, cancellationToken);

    public async Task<bool> ExistsActiveSameTargetAsync(
        DiscountTargetType targetType,
        int? productId,
        int? userId,
        int? categoryId,
        int? productSizeId,
        int? productColorId,
        int? excludingDiscountId,
        CancellationToken cancellationToken = default)
    {
        var query = context.Discount.Where(d => d.IsActive && d.TargetType == targetType);

        if (excludingDiscountId.HasValue)
            query = query.Where(d => d.Id != excludingDiscountId.Value);

        return targetType switch
        {
            DiscountTargetType.Product =>
                productId.HasValue
                && await query.AnyAsync(d =>
                    d.ProductId == productId.Value
                    && d.ProductSizeId == productSizeId
                    && d.ProductColorId == productColorId,
                    cancellationToken),
            DiscountTargetType.User =>
                userId.HasValue && await query.AnyAsync(d => d.UserId == userId.Value, cancellationToken),
            DiscountTargetType.Category =>
                categoryId.HasValue && await query.AnyAsync(d => d.CategoryId == categoryId.Value, cancellationToken),
            _ => false
        };
    }

    public async Task<IReadOnlyList<Discount>> GetActiveForCartAsync(
        int userId,
        IReadOnlyCollection<int> productIds,
        IReadOnlyCollection<int> categoryIds,
        CancellationToken cancellationToken = default)
    {
        var products = productIds.Distinct().ToList();
        var categories = categoryIds.Distinct().ToList();

        return await context.Discount
            .AsNoTracking()
            .Where(d => d.IsActive && (
                (d.TargetType == DiscountTargetType.User && d.UserId == userId) ||
                (d.TargetType == DiscountTargetType.Product && d.ProductId != null && products.Contains(d.ProductId.Value)) ||
                (d.TargetType == DiscountTargetType.Category && d.CategoryId != null && categories.Contains(d.CategoryId.Value))))
            .ToListAsync(cancellationToken);
    }
}
