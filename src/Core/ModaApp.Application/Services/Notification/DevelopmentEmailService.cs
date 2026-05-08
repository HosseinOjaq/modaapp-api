using ModaApp.Application.Common.Contracts;
using ModaApp.Domain.Caching.Abstractions;
using ModaApp.Domain.Caching.Enums;
using ModaApp.Domain.Configuration.Email;
using Microsoft.Extensions.Options;

namespace ModaApp.Application.Services.Notification;

public sealed class DevelopmentEmailService(ICache cache, IOptions<EmailTokenProviderConfiguration> options) : IEmailService
{
    private readonly EmailTokenProviderConfiguration _opt = options.Value;

    public bool Send(string to, string message, string title) => true;

    public Task<string> GenerateTokenAsync(string email)
    {
        var rnd = Random.Shared.Next(_opt.MinNumber, _opt.MaxNumber + 1);
        var token = rnd.ToString($"D{_opt.DigitCount}");
        var key = $"otp-email|{email}";
        cache.Set(key, token, TimeSpan.FromSeconds(_opt.Duration), CacheInstanceType.Default);
        return Task.FromResult(token);
    }

    public Task<bool> VerifyTokenAsync(string token, string email)
    {
        var key = $"otp-email|{email}";
        var saved = cache.Get<string>(key, CacheInstanceType.Default);
        return Task.FromResult(!string.IsNullOrEmpty(saved) && saved == token);
    }
}
