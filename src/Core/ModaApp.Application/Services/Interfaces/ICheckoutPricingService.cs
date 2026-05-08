using ModaApp.Application.Services.Models;

namespace ModaApp.Application.Services.Interfaces;

public interface ICheckoutPricingService
{
    Task<CartPricingSnapshot> PriceCartAsync(int userId, IReadOnlyList<CheckoutCartLine> lines, CancellationToken cancellationToken = default);
}
