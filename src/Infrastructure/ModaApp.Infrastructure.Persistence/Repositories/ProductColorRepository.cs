using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.ProductColors;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using ModaApp.Infrastructure.Persistence.Extensions;

namespace ModaApp.Infrastructure.Persistence.Repositories;

public class ProductColorRepository(ModaAppDbContext context) : IProductColorRepository
{
    public async Task<PagedResult<ProductColor>> GetAllAsync(GetAllProductColorRequestDto request)
    {
        var query = context.ProductColor.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Title))
            query = query.Where(x => x.Title.Contains(request.Title));

        return await query
            .AsNoTracking()
            .OrderBy(x => x.Title)
            .ToPagedAsync(request.Pagination);
    }

    public async ValueTask<ProductColor?> FindAsync(int id)
        => await context.ProductColor.FindAsync(id);

    public void Add(ProductColor entity) => context.ProductColor.Add(entity);

    public void Delete(ProductColor entity) => context.ProductColor.Remove(entity);

    public async Task<ProductColor?> GetAsNoTrackingAsync(int id)
        => await context.ProductColor.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<bool> AnyAsync(Expression<Func<ProductColor, bool>> expression, CancellationToken cancellationToken = default)
        => await context.ProductColor.AnyAsync(expression, cancellationToken);

    public async Task<bool> HasVariantsAsync(int productColorId, CancellationToken cancellationToken = default)
        => await context.ProductVariant.AnyAsync(v => v.ProductColorId == productColorId, cancellationToken);
}
