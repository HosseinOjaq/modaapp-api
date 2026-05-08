using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Categories;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using ModaApp.Infrastructure.Persistence.Extensions;

namespace ModaApp.Infrastructure.Persistence.Repositories;

public class CategoryRepository(ModaAppDbContext context) : ICategoryRepository
{
    public async Task<PagedResult<Category>> GetAllAsync(GetAllCategoryRequestDto request)
    {
        var query = context.Categories.AsQueryable();

        if (request.ParentCategoryId.HasValue)
            query = query.Where(x => x.ParentCategoryId == request.ParentCategoryId);

        if (!string.IsNullOrWhiteSpace(request.Name))
            query = query.Where(x => x.Name.Contains(request.Name));

        return await query
            .AsNoTracking()
            .ToPagedAsync(request.Pagination);
    }

    public async ValueTask<Category?> FindAsync(int id)
        => await context.Categories.FindAsync(id);

    public void Add(Category category) => context.Categories.Add(category);

    public void Delete(Category category) => context.Categories.Remove(category);

    public async Task<Category?> GetAsNoTrackingAsync(int id)
        => await context.Categories.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<bool> AnyAsync(Expression<Func<Category, bool>> expression, CancellationToken cancellationToken = default)
        => await context.Categories.AnyAsync(expression, cancellationToken);

    public async Task<bool> AnyChildAsync(int parentId, CancellationToken cancellationToken = default)
        => await context.Categories.AnyAsync(x => x.ParentCategoryId == parentId, cancellationToken);

    public async Task<bool> HasDependenciesAsync(int categoryId, CancellationToken cancellationToken = default)
    {
        var hasProducts = await context.Product.AnyAsync(p => p.CategoryId == categoryId, cancellationToken);
        var hasBrands = await context.Brand.AnyAsync(b => b.CategoryId == categoryId, cancellationToken);
        return hasProducts || hasBrands;
    }
}
