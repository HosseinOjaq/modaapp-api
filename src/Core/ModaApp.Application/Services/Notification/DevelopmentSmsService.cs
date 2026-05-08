using ModaApp.Application.Common.Contracts;
using ModaApp.Domain.Caching.Abstractions;
using ModaApp.Domain.Caching.Enums;
using ModaApp.Domain.Configuration.SMS;
using Microsoft.Extensions.Options;

namespace ModaApp.Application.Services.Notification;

public sealed class DevelopmentSmsService(ICache cache, IOptions<PhoneNumberTokenProviderConfiguration> options) : ISmsService
{
    private readonly PhoneNumberTokenProviderConfiguration _opt = options.Value;

    public bool Send(string phoneNumber, string message) => true;

    public Task<string> GenerateTokenAsync(string phoneNumber)
    {
        var rnd = Random.Shared.Next(_opt.MinNumber, _opt.MaxNumber + 1);
        var token = rnd.ToString($"D{_opt.DigitCount}");
        var key = $"otp-sms|{phoneNumber}";
        cache.Set(key, token, TimeSpan.FromSeconds(_opt.Duration), CacheInstanceType.Default);
        return Task.FromResult(token);
    }

    public Task<bool> VerifyTokenAsync(string token, string phoneNumber)
    {
        var key = $"otp-sms|{phoneNumber}";
        var saved = cache.Get<string>(key, CacheInstanceType.Default);
        return Task.FromResult(!string.IsNullOrEmpty(saved) && saved == token);
    }
}
