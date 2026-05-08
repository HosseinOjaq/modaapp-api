using ModaApp.Domain.Enums;

namespace ModaApp.Application.Features.Discounts.Commands;

public record UpdateDiscountRequest : IRequest<OperationResult>
{
    public int Id { get; init; }
    public DiscountTargetType TargetType { get; init; }
    public int? ProductId { get; init; }
    public int? UserId { get; init; }
    public int? CategoryId { get; init; }

    public int? ProductSizeId { get; init; }
    public int? ProductColorId { get; init; }

    public DiscountValueType ValueType { get; init; }
    public decimal Value { get; init; }

    public decimal? MinDiscountAmount { get; init; }
    public decimal? MaxDiscountAmount { get; init; }

    public bool IsActive { get; init; }
}
