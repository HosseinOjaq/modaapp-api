using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.ProductLikes;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using ModaApp.Infrastructure.Persistence.Extensions;

namespace ModaApp.Infrastructure.Persistence.Repositories;

public class ProductLikeRepository(ModaAppDbContext context) : IProductLikeRepository
{
    public async Task<PagedResult<ProductLike>> GetAllAsync(GetAllProductLikeRequestDto request)
    {
        var query = context.ProductLike.AsQueryable();

        if (request.ProductId.HasValue)
            query = query.Where(x => x.ProductId == request.ProductId.Value);

        if (request.UserId.HasValue)
            query = query.Where(x => x.UserId == request.UserId.Value);

        return await query
            .AsNoTracking()
            .OrderByDescending(x => x.Id)
            .ToPagedAsync(request.Pagination);
    }

    public async ValueTask<ProductLike?> FindAsync(int id)
        => await context.ProductLike.FindAsync(id);

    public void Add(ProductLike entity) => context.ProductLike.Add(entity);

    public void Delete(ProductLike entity) => context.ProductLike.Remove(entity);

    public async Task<ProductLike?> GetAsNoTrackingAsync(int id)
        => await context.ProductLike.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<bool> AnyAsync(Expression<Func<ProductLike, bool>> expression, CancellationToken cancellationToken = default)
        => await context.ProductLike.AnyAsync(expression, cancellationToken);
}
