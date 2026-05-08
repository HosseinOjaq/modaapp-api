namespace ModaApp.Domain.Enums;

/// <summary>تخفیف روی کدام موجودیت اعمال می‌شود.</summary>
public enum DiscountTargetType : byte
{
    Product = 1,
    User = 2,
    Category = 3
}
