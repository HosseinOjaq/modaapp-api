namespace ModaApp.Application.Features.Orders.Queries;

public sealed class GetAllOrderResponse
{
    public int Id { get; init; }
    public int UserId { get; init; }
    public decimal OrderSum { get; init; }
    public bool IsFinaly { get; init; }
    public DateTime CreateDate { get; init; }
    public int Code { get; init; }
    public bool IsCancelled { get; init; }
    public DateTime? CancelledAtUtc { get; init; }
    public string? CancelReason { get; init; }
}
