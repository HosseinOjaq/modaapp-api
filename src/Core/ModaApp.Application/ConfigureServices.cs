using System.Reflection;
using FluentValidation;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using ModaApp.Application.Common.Behaviors;
using ModaApp.Application.Common.Caching;
using ModaApp.Application.Common.Contracts;
using ModaApp.Application.Common.Services;
using ModaApp.Application.Mappings;
using ModaApp.Application.Mappings.Contracts;
using ModaApp.Application.Services.Implementations;
using ModaApp.Application.Services.Interfaces;
using ModaApp.Application.Services.Notification;
using ModaApp.Domain.Caching.Abstractions;
using ModaApp.Domain.Configuration.Email;
using ModaApp.Domain.Configuration.SMS;

namespace ModaApp.Application;

public static class ConfigureServices
{
    public static IServiceCollection RegisterApplicationServices(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddValidatorsFromAssembly(Assembly.GetExecutingAssembly());
        services.AddMediatR(cfg =>
        {
            cfg.RegisterServicesFromAssembly(Assembly.GetExecutingAssembly());
            cfg.AddBehavior(typeof(IPipelineBehavior<,>), typeof(ValidationBehavior<,>));
        });

        services.AddSingleton<ICache, InMemoryCacheService>();
        services.Configure<PhoneNumberTokenProviderConfiguration>(configuration.GetSection(nameof(PhoneNumberTokenProviderConfiguration)));
        services.Configure<EmailTokenProviderConfiguration>(configuration.GetSection(nameof(EmailTokenProviderConfiguration)));
        services.AddSingleton<IPhoneNumberTokenProviderConfiguration>(sp =>
            sp.GetRequiredService<IOptions<PhoneNumberTokenProviderConfiguration>>().Value);

        services.AddScoped<ISmsService, DevelopmentSmsService>();
        services.AddScoped<IEmailService, DevelopmentEmailService>();

        services.AddScoped<IPermissionService, PermissionService>();
        services.AddScoped<IAccountingService, AccountingService>();
        services.AddScoped<ICheckoutPricingService, CheckoutPricingService>();

        services.AddSingleton<ITagMapperService, TagMapperService>();
        services.AddSingleton<IBrandMapperService, BrandMapperService>();
        services.AddSingleton<ICategoryMapperService, CategoryMapperService>();
        services.AddSingleton<IDiscountMapperService, DiscountMapperService>();
        services.AddSingleton<IProductSizeMapperService, ProductSizeMapperService>();
        services.AddSingleton<IProductColorMapperService, ProductColorMapperService>();
        services.AddSingleton<IProductMapperService, ProductMapperService>();
        services.AddSingleton<IProductVariantMapperService, ProductVariantMapperService>();

        return services;
    }
}
