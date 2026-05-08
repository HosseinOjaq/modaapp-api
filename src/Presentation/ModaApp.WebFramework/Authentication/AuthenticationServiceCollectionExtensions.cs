using System.Text;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using ModaApp.Common.Models;

namespace ModaApp.WebFramework.Authentication;

public static class AuthenticationServiceCollectionExtensions
{
    public static IServiceCollection AddModaJwtAuthentication(this IServiceCollection services, IConfiguration configuration)
    {
        var siteSettings = configuration.GetSection(nameof(SiteSettings)).Get<SiteSettings>()
            ?? throw new InvalidOperationException("SiteSettings is missing.");
        var jwt = siteSettings.JwtSettings;

        var signingKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.SecretKey));
        var encryptKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwt.EncryptKey));

        var tokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuerSigningKey = true,
            IssuerSigningKey = signingKey,
            TokenDecryptionKey = encryptKey,
            RequireExpirationTime = true,
            ValidateLifetime = true,
            ValidateIssuer = true,
            ValidIssuer = jwt.Issuer,
            ValidateAudience = true,
            ValidAudience = jwt.Audience,
            ClockSkew = TimeSpan.Zero
        };

        services.AddSingleton(tokenValidationParameters);
        services.AddSingleton<IOptions<TokenValidationParameters>>(Options.Create(tokenValidationParameters));

        services.AddAuthentication(options =>
        {
            options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
            options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
        }).AddJwtBearer(options =>
        {
            options.TokenValidationParameters = tokenValidationParameters;
        });

        return services;
    }
}
