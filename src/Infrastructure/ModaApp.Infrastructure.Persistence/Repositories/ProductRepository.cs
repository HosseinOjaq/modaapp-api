using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.Products;
using ModaApp.Domain.Entities;
using ModaApp.Domain.Repositories;
using Microsoft.EntityFrameworkCore;
using ModaApp.Infrastructure.Persistence.Extensions;

namespace ModaApp.Infrastructure.Persistence.Repositories;

public class ProductRepository(ModaAppDbContext context) : IProductRepository
{
    public async Task<PagedResult<Product>> GetAllAsync(GetAllProductRequestDto request)
    {
        var query = context.Product.AsQueryable();

        if (!string.IsNullOrWhiteSpace(request.Title))
            query = query.Where(x => x.Title.Contains(request.Title));

        if (request.CategoryId.HasValue)
            query = query.Where(x => x.CategoryId == request.CategoryId.Value);

        if (request.BrandId.HasValue)
            query = query.Where(x => x.BrandId == request.BrandId.Value);

        if (request.Active.HasValue)
            query = query.Where(x => x.Active == request.Active.Value);

        return await query
            .AsNoTracking()
            .OrderBy(x => x.Id)
            .ToPagedAsync(request.Pagination);
    }

    public async ValueTask<Product?> FindAsync(int id)
        => await context.Product.FindAsync(id);

    public void Add(Product product) => context.Product.Add(product);

    public void Delete(Product product) => context.Product.Remove(product);

    public async Task<Product?> GetAsNoTrackingAsync(int id)
        => await context.Product.AsNoTracking().FirstOrDefaultAsync(x => x.Id == id);

    public async Task<bool> AnyAsync(Expression<Func<Product, bool>> expression, CancellationToken cancellationToken = default)
        => await context.Product.AnyAsync(expression, cancellationToken);

    public async Task<bool> HasDependenciesAsync(int productId, CancellationToken cancellationToken = default)
    {
        return await context.OrderDetail.AnyAsync(o => o.ProductId == productId, cancellationToken)
               || await context.ShoppingItem.AnyAsync(s => s.ProductId == productId, cancellationToken)
               || await context.ProductVariant.AnyAsync(v => v.ProductId == productId, cancellationToken)
               || await context.ProductFile.AnyAsync(f => f.ProductId == productId, cancellationToken)
               || await context.ProductTag.AnyAsync(t => t.ProductId == productId, cancellationToken)
               || await context.ProductLike.AnyAsync(l => l.ProductId == productId, cancellationToken)
               || await context.ProductRating.AnyAsync(r => r.ProductId == productId, cancellationToken);
    }
}
