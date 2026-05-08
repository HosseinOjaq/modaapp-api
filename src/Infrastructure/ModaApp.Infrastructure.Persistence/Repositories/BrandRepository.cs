using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Brands;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using ModaApp.Infrastructure.Persistence.Extensions;

namespace ModaApp.Infrastructure.Persistence.Repositories;

public class BrandRepository(ModaAppDbContext context) : IBrandRepository
{
    public async Task<PagedResult<Brand>> GetAllAsync(GetAllBrandRequestDto request)
    {
        var query = context.Brand.AsQueryable();

        if (request.CategoryId.HasValue)
            query = query.Where(x => x.CategoryId == request.CategoryId);

        if (!string.IsNullOrWhiteSpace(request.Title))
            query = query.Where(x => x.Title.Contains(request.Title));

        return await query
            .AsNoTracking()
            .ToPagedAsync(request.Pagination);
    }

    public async ValueTask<Brand?> FindAsync(int id)
        => await context.Brand.FindAsync(id);

    public void Add(Brand brand) => context.Brand.Add(brand);

    public void Delete(Brand brand) => context.Brand.Remove(brand);

    public async Task<Brand?> GetAsNoTrackingAsync(int id)
        => await context.Brand.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<bool> AnyAsync(Expression<Func<Brand, bool>> expression, CancellationToken cancellationToken = default)
        => await context.Brand.AnyAsync(expression, cancellationToken);

    public async Task<bool> HasProductsAsync(int brandId, CancellationToken cancellationToken = default)
        => await context.Product.AnyAsync(p => p.BrandId == brandId, cancellationToken);
}
