namespace ModaApp.Domain.Entities;

public class Order
{
    public int Id { get; private set; }
    public int UserId { get; private set; }
    public decimal OrderSum { get; private set; }
    public bool IsFinaly { get; private set; }
    public DateTime CreateDate { get; private set; }
    public int Code { get; private set; } = 1000;

    public bool IsCancelled { get; private set; }
    public DateTime? CancelledAtUtc { get; private set; }
    public string? CancelReason { get; private set; }

    public User User { get; private set; } = default!;
    public ICollection<Payment> Payments { get; private set; } = default!;
    public ICollection<OrderDetail> OrderDetails { get; private set; } = default!;

    public static Order Create(int userId, decimal orderSum, bool isFinaly, int code)
        => new()
        {
            UserId = userId,
            OrderSum = orderSum,
            IsFinaly = isFinaly,
            CreateDate = DateTime.UtcNow,
            Code = code,
            IsCancelled = false
        };

    public void MarkCancelled(string? reason)
    {
        IsCancelled = true;
        CancelledAtUtc = DateTime.UtcNow;
        CancelReason = reason;
    }

    public void Update(decimal orderSum, bool isFinaly)
    {
        OrderSum = orderSum;
        IsFinaly = isFinaly;
    }
}
