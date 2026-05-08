namespace ModaApp.Application.Common.Messages;

public static class ValidationMessages
{
    public const string TitleRequired = "عنوان الزامی است";
    public const string NameRequired = "نام الزامی است";
    public const string DuplicateTitle = "عنوان تکراری می باشد";
    public const string DuplicateName = "نام تکراری می باشد";
    public const string InvalidId = "شناسه نامعتبر است";
    public const string CategoryNotFound = "دسته‌بندی یافت نشد";
    public const string ParentCategoryNotFound = "دسته والد یافت نشد";
    public const string TagInUse = "برچسب به محصول متصل است و قابل حذف نیست";
    public const string BrandHasProducts = "برند دارای محصول است و قابل حذف نیست";
    public const string CategoryHasChildren = "ابتدا زیرمجموعه‌ها را حذف کنید";
    public const string CategoryInUse = "دسته‌بندی دارای محصول یا برند است و قابل حذف نیست";
    public const string DuplicateDiscount = "برای این هدف، تخفیف فعال دیگری وجود دارد";
    public const string DiscountTargetMismatch = "نوع هدف با شناسهٔ محصول، کاربر یا دسته هم‌خوان نیست";
    public const string DiscountMinMaxInvalid = "حداقل مبلغ تخفیف نمی‌تواند بیشتر از حداکثر باشد";
    public const string DiscountSizeColorOnlyForProduct = "سایز و رنگ فقط برای تخفیف روی محصول مجاز است";
    public const string DiscountVariantScopeInvalid = "برای این محصول واریانتی با این سایز و/یا رنگ ثبت نشده است";
    public const string ProductSizeInUse = "سایز در واریانت محصول استفاده شده و قابل حذف نیست";
    public const string ProductColorInUse = "رنگ در واریانت محصول استفاده شده و قابل حذف نیست";
    public const string ProductInUse = "محصول دارای سفارش، سبد یا وابستگی دیگر است و قابل حذف نیست";
    public const string ProductNotFound = "محصول یافت نشد";
    public const string DuplicateProductVariant = "برای این محصول، این ترکیب سایز و رنگ قبلاً ثبت شده است";
    public const string ProductSizeNotFound = "سایز یافت نشد";
    public const string ProductColorNotFound = "رنگ یافت نشد";
    public const string UserNotFound = "کاربر یافت نشد";
    public const string OrderNotFound = "سفارش یافت نشد";
    public const string PaymentNotFound = "پرداخت یافت نشد";
    public const string RoleNotFound = "نقش یافت نشد";
    public const string DuplicateProductTag = "این برچسب قبلاً برای این محصول ثبت شده است";
    public const string DuplicateShoppingItem = "این محصول قبلاً در سبد کاربر وجود دارد";
    public const string DuplicateProductLike = "این محصول قبلاً توسط کاربر پسند شده است";
    public const string DuplicateUserRole = "این نقش قبلاً به کاربر اختصاص داده شده است";
    public const string DuplicateRolePermission = "این مجوز قبلاً برای این نقش ثبت شده است";
    public const string RoleInUse = "نقش دارای کاربر یا مجوز است و قابل حذف نیست";
    public const string RatingOutOfRange = "امتیاز باید بین ۱ تا ۵ باشد";
    public const string InsufficientStock = "موجودی این تنوع کافی نیست";
    public const string EmptyCart = "سبد خرید خالی است";
    public const string CartLineNotFound = "آیتم سبد یافت نشد";
    public const string ProductInactive = "محصول غیرفعال است و قابل افزودن به سبد نیست";
    public const string OrderAlreadyCancelled = "این سفارش قبلاً لغو شده است";
    public const string OrderNotOwned = "این سفارش متعلق به شما نیست";
    public const string OrderCannotCancelAfterPayment = "این سفارش دارای پرداخت نهایی است؛ برای لغو با پشتیبانی تماس بگیرید.";
}
