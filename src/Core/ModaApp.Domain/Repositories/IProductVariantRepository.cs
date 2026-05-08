using System.Linq.Expressions;
using ModaApp.Domain.Dtos.Pagination;
using ModaApp.Domain.Dtos.ProductVariants;
using ModaApp.Domain.Entities;

namespace ModaApp.Domain.Repositories;

public interface IProductVariantRepository
{
    Task<PagedResult<ProductVariant>> GetAllAsync(GetAllProductVariantRequestDto request);
    void Add(ProductVariant entity);
    void Delete(ProductVariant entity);
    ValueTask<ProductVariant?> FindAsync(int id);
    Task<ProductVariant?> GetAsNoTrackingWithDetailsAsync(int id, CancellationToken cancellationToken = default);
    Task<ProductVariant?> GetAsNoTrackingWithProductAsync(int id, CancellationToken cancellationToken = default);
    Task<bool> AnyAsync(Expression<Func<ProductVariant, bool>> expression, CancellationToken cancellationToken = default);
    Task<bool> CombinationExistsAsync(int productId, int productSizeId, int productColorId, int? excludingVariantId, CancellationToken cancellationToken = default);

    /// <summary>
    /// آیا برای این محصول حداقل یک واریانت با فیلتر اختیاری سایز/رنگ وجود دارد؟
    /// </summary>
    Task<bool> ExistsForProductWithOptionalSizeColorAsync(int productId, int? productSizeId, int? productColorId, CancellationToken cancellationToken = default);
}
