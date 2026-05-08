using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.ProductVariants;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using ModaApp.Infrastructure.Persistence.Extensions;

namespace ModaApp.Infrastructure.Persistence.Repositories;

public class ProductVariantRepository(ModaAppDbContext context) : IProductVariantRepository
{
    public async Task<PagedResult<ProductVariant>> GetAllAsync(GetAllProductVariantRequestDto request)
    {
        var query = context.ProductVariant
            .Include(v => v.ProductSize)
            .Include(v => v.ProductColor)
            .AsQueryable();

        if (request.ProductId.HasValue)
            query = query.Where(v => v.ProductId == request.ProductId.Value);

        if (request.ProductSizeId.HasValue)
            query = query.Where(v => v.ProductSizeId == request.ProductSizeId.Value);

        if (request.ProductColorId.HasValue)
            query = query.Where(v => v.ProductColorId == request.ProductColorId.Value);

        return await query
            .AsNoTracking()
            .OrderBy(v => v.ProductId)
            .ThenBy(v => v.Id)
            .ToPagedAsync(request.Pagination);
    }

    public async ValueTask<ProductVariant?> FindAsync(int id)
        => await context.ProductVariant.FindAsync(id);

    public void Add(ProductVariant entity) => context.ProductVariant.Add(entity);

    public void Delete(ProductVariant entity) => context.ProductVariant.Remove(entity);

    public async Task<ProductVariant?> GetAsNoTrackingWithDetailsAsync(int id, CancellationToken cancellationToken = default)
        => await context.ProductVariant
            .AsNoTracking()
            .Include(v => v.ProductSize)
            .Include(v => v.ProductColor)
            .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);

    public async Task<ProductVariant?> GetAsNoTrackingWithProductAsync(int id, CancellationToken cancellationToken = default)
        => await context.ProductVariant
            .AsNoTracking()
            .Include(v => v.Product)
            .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);

    public async Task<bool> AnyAsync(Expression<Func<ProductVariant, bool>> expression, CancellationToken cancellationToken = default)
        => await context.ProductVariant.AnyAsync(expression, cancellationToken);

    public async Task<bool> CombinationExistsAsync(int productId, int productSizeId, int productColorId, int? excludingVariantId, CancellationToken cancellationToken = default)
    {
        var query = context.ProductVariant.Where(v =>
            v.ProductId == productId &&
            v.ProductSizeId == productSizeId &&
            v.ProductColorId == productColorId);

        if (excludingVariantId.HasValue)
            query = query.Where(v => v.Id != excludingVariantId.Value);

        return await query.AnyAsync(cancellationToken);
    }

    public async Task<bool> ExistsForProductWithOptionalSizeColorAsync(int productId, int? productSizeId, int? productColorId, CancellationToken cancellationToken = default)
    {
        var query = context.ProductVariant.Where(v => v.ProductId == productId);

        if (productSizeId.HasValue)
            query = query.Where(v => v.ProductSizeId == productSizeId.Value);

        if (productColorId.HasValue)
            query = query.Where(v => v.ProductColorId == productColorId.Value);

        return await query.AnyAsync(cancellationToken);
    }
}
