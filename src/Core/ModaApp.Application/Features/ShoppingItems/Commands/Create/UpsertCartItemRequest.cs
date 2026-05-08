namespace ModaApp.Application.Features.ShoppingItems.Commands;

/// <summary>
/// افزودن یا به‌روزرسانی تعداد در سبد (بر اساس کاربر + واریانت).
/// مقدار quantity = حذف خط از سبد.
/// </summary>
public record UpsertCartItemRequest : IRequest<OperationResult<UpsertCartItemResponse>>
{
    public int UserId { get; init; }
    public int ProductVariantId { get; init; }
    public int Quantity { get; init; }
}
