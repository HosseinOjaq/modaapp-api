using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using ModaApp.Application.Common.Contracts;
using Microsoft.Extensions.DependencyInjection;
using ModaApp.Infrastructure.Persistence.SeedData;
using ModaApp.Domain.Repositories;
using ModaApp.Infrastructure.Persistence.Repositories;

namespace ModaApp.Infrastructure.Persistence;

public static class ConfigureServices
{
    public static IServiceCollection RegisterPersistenceServices(this IServiceCollection services, IConfiguration configuration)
    {
        services
            .AddDbContext<ModaAppDbContext>(
            options => options.UseSqlServer(configuration
            .GetConnectionString("ModaAppDbContext")));

        services.AddScoped<IUnitOfWork, UnitOfWork>();

        // Services
        services.AddScoped<ISeedService, SeedService>();

        services.AddScoped<ITagRepository, TagRepository>();
        services.AddScoped<IBrandRepository, BrandRepository>();
        services.AddScoped<ICategoryRepository, CategoryRepository>();
        services.AddScoped<IUserRepository, UserRepository>();
        services.AddScoped<IRefreshTokenRepository, RefreshTokenRepository>();
        services.AddScoped<IPermissionRepository, PermissionRepository>();
        services.AddScoped<IDiscountRepository, DiscountRepository>();
        services.AddScoped<IProductSizeRepository, ProductSizeRepository>();
        services.AddScoped<IProductColorRepository, ProductColorRepository>();
        services.AddScoped<IProductRepository, ProductRepository>();
        services.AddScoped<IProductVariantRepository, ProductVariantRepository>();
        services.AddScoped<IProductFileRepository, ProductFileRepository>();
        services.AddScoped<IProductTagRepository, ProductTagRepository>();
        services.AddScoped<IProductRatingRepository, ProductRatingRepository>();
        services.AddScoped<IProductLikeRepository, ProductLikeRepository>();
        services.AddScoped<IPageVisitRepository, PageVisitRepository>();
        services.AddScoped<IUserAddressRepository, UserAddressRepository>();
        services.AddScoped<IShoppingItemRepository, ShoppingItemRepository>();
        services.AddScoped<IPaymentRepository, PaymentRepository>();
        services.AddScoped<IOrderRepository, OrderRepository>();
        services.AddScoped<IOrderDetailRepository, OrderDetailRepository>();
        services.AddScoped<IRoleRepository, RoleRepository>();
        services.AddScoped<IUserRoleRepository, UserRoleRepository>();
        services.AddScoped<IRolePermissionRepository, RolePermissionRepository>();
        services.AddScoped<IPermissionCatalogRepository, PermissionCatalogRepository>();

        return services;
    }
}