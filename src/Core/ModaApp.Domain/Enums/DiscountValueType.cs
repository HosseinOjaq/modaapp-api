namespace ModaApp.Domain.Enums;

/// <summary>مقدار تخفیف به صورت درصد از مبلغ پایه یا مبلغ ثابت.</summary>
public enum DiscountValueType : byte
{
    Percent = 1,
    FixedAmount = 2
}
