using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.ProductTags;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using ModaApp.Infrastructure.Persistence.Extensions;

namespace ModaApp.Infrastructure.Persistence.Repositories;

public class ProductTagRepository(ModaAppDbContext context) : IProductTagRepository
{
    public async Task<PagedResult<ProductTags>> GetAllAsync(GetAllProductTagRequestDto request)
    {
        var query = context.ProductTag.AsQueryable();

        if (request.ProductId.HasValue)
            query = query.Where(x => x.ProductId == request.ProductId.Value);

        if (request.TagId.HasValue)
            query = query.Where(x => x.TagId == request.TagId.Value);

        return await query
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .ToPagedAsync(request.Pagination);
    }

    public async ValueTask<ProductTags?> FindAsync(int id)
        => await context.ProductTag.FindAsync(id);

    public void Add(ProductTags entity) => context.ProductTag.Add(entity);

    public void Delete(ProductTags entity) => context.ProductTag.Remove(entity);

    public async Task<ProductTags?> GetAsNoTrackingAsync(int id)
        => await context.ProductTag.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<bool> AnyAsync(Expression<Func<ProductTags, bool>> expression, CancellationToken cancellationToken = default)
        => await context.ProductTag.AnyAsync(expression, cancellationToken);
}
