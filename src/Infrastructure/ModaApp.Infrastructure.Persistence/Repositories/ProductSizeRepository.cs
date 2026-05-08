using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.ProductSizes;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using ModaApp.Infrastructure.Persistence.Extensions;

namespace ModaApp.Infrastructure.Persistence.Repositories;

public class ProductSizeRepository(ModaAppDbContext context) : IProductSizeRepository
{
    public async Task<PagedResult<ProductSize>> GetAllAsync(GetAllProductSizeRequestDto request)
    {
        var query = context.ProductSize.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Title))
            query = query.Where(x => x.Title.Contains(request.Title));

        return await query
            .AsNoTracking()
            .OrderBy(x => x.Title)
            .ToPagedAsync(request.Pagination);
    }

    public async ValueTask<ProductSize?> FindAsync(int id)
        => await context.ProductSize.FindAsync(id);

    public void Add(ProductSize entity) => context.ProductSize.Add(entity);

    public void Delete(ProductSize entity) => context.ProductSize.Remove(entity);

    public async Task<ProductSize?> GetAsNoTrackingAsync(int id)
        => await context.ProductSize.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<bool> AnyAsync(Expression<Func<ProductSize, bool>> expression, CancellationToken cancellationToken = default)
        => await context.ProductSize.AnyAsync(expression, cancellationToken);

    public async Task<bool> HasVariantsAsync(int productSizeId, CancellationToken cancellationToken = default)
        => await context.ProductVariant.AnyAsync(v => v.ProductSizeId == productSizeId, cancellationToken);
}
