using MediatR;
using ModaApp.Common.Models;

namespace ModaApp.Application.Features.Orders.Commands;

public enum OrderCancellationKind
{
    ByCustomer = 1,
    ByAdmin = 2
}

public sealed record CancelOrderRequest : IRequest<OperationResult>
{
    public int OrderId { get; init; }
    public OrderCancellationKind Kind { get; init; }
    /// <summary>شناسه کاربر فروشگاه هنگام <see cref="OrderCancellationKind.ByCustomer"/>.</summary>
    public int? CustomerUserId { get; init; }
    /// <summary>توضیح لغو (اختیاری؛ معمولاً برای ادمین).</summary>
    public string? Reason { get; init; }
}
