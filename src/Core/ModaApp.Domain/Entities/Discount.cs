using ModaApp.Domain.Enums;

namespace ModaApp.Domain.Entities;

public class Discount
{
    public int Id { get; private set; }
    public DiscountTargetType TargetType { get; private set; }
    public int? ProductId { get; private set; }
    public int? UserId { get; private set; }
    public int? CategoryId { get; private set; }

    /// <summary>فقط برای TargetType=Product؛ null یعنی همهٔ سایزها.</summary>
    public int? ProductSizeId { get; private set; }
    /// <summary>فقط برای TargetType=Product؛ null یعنی همهٔ رنگ‌ها.</summary>
    public int? ProductColorId { get; private set; }

    public DiscountValueType ValueType { get; private set; }
    /// <summary>درصد (۰ تا ۱۰۰) یا مبلغ ثابت تخفیف.</summary>
    public decimal Value { get; private set; }

    /// <summary>کف مبلغ تخفیف اعمال‌شده (null = بدون کف جز صفر).</summary>
    public decimal? MinDiscountAmount { get; private set; }
    /// <summary>سقف مبلغ تخفیف اعمال‌شده (null = بدون سقف).</summary>
    public decimal? MaxDiscountAmount { get; private set; }

    public bool IsActive { get; private set; }

    public Product? Product { get; private set; }
    public User? User { get; private set; }
    public Category? Category { get; private set; }
    public ProductSize? ProductSize { get; private set; }
    public ProductColor? ProductColor { get; private set; }

    /// <summary>
    /// آیا این تخفیف روی یک واریانت مشخص (با سایز و رنگ خط فروش) اعمال می‌شود؟
    /// </summary>
    public bool AppliesToProductVariant(int productId, int variantProductSizeId, int variantProductColorId)
    {
        if (TargetType != DiscountTargetType.Product || ProductId != productId || !IsActive)
            return false;
        if (ProductSizeId.HasValue && ProductSizeId.Value != variantProductSizeId)
            return false;
        if (ProductColorId.HasValue && ProductColorId.Value != variantProductColorId)
            return false;
        return true;
    }

    public static Discount Create(
        DiscountTargetType targetType,
        int? productId,
        int? userId,
        int? categoryId,
        int? productSizeId,
        int? productColorId,
        DiscountValueType valueType,
        decimal value,
        decimal? minDiscountAmount,
        decimal? maxDiscountAmount,
        bool isActive = true)
        => new()
        {
            TargetType = targetType,
            ProductId = productId,
            UserId = userId,
            CategoryId = categoryId,
            ProductSizeId = productSizeId,
            ProductColorId = productColorId,
            ValueType = valueType,
            Value = value,
            MinDiscountAmount = minDiscountAmount,
            MaxDiscountAmount = maxDiscountAmount,
            IsActive = isActive
        };

    public void Update(
        DiscountTargetType targetType,
        int? productId,
        int? userId,
        int? categoryId,
        int? productSizeId,
        int? productColorId,
        DiscountValueType valueType,
        decimal value,
        decimal? minDiscountAmount,
        decimal? maxDiscountAmount,
        bool isActive)
    {
        TargetType = targetType;
        ProductId = productId;
        UserId = userId;
        CategoryId = categoryId;
        ProductSizeId = productSizeId;
        ProductColorId = productColorId;
        ValueType = valueType;
        Value = value;
        MinDiscountAmount = minDiscountAmount;
        MaxDiscountAmount = maxDiscountAmount;
        IsActive = isActive;
    }
}
