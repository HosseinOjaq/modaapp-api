using ModaApp.Domain.Enums;

namespace ModaApp.Domain.Entities;

public class Payment
{
    public int Id { get; private set; }
    public string? Authority { get; private set; }
    public int OrderId { get; private set; }
    public DateTime Date { get; private set; }
    public int StatusCode { get; private set; }
    public PaymentStatus Status { get; private set; }
    public long RefrencID { get; private set; }
    public decimal Price { get; private set; }

    public Order Order { get; private set; } = default!;

    public static Payment Create(
        int orderId,
        decimal price,
        PaymentStatus status,
        int statusCode,
        long refrencId,
        string? authority = null)
        => new()
        {
            OrderId = orderId,
            Price = price,
            Status = status,
            StatusCode = statusCode,
            RefrencID = refrencId,
            Authority = authority,
            Date = DateTime.UtcNow
        };

    public void Update(PaymentStatus status, int statusCode, string? authority)
    {
        Status = status;
        StatusCode = statusCode;
        Authority = authority;
    }
}
