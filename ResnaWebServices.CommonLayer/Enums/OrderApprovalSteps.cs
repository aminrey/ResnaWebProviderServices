namespace ResnaWebServices.CommonLayer.Enums;

/// <summary>
/// مراحل تأیید سفارش (Flags - قابل ترکیب)
/// در حالت دستی (Manual) مشخص می‌کند کدام مراحل باید تأیید شوند
/// </summary>
[Flags]
public enum OrderApprovalSteps
{
    /// <summary>
    /// بدون مرحله (برای حالت خودکار)
    /// </summary>
    None = 0,

    /// <summary>
    /// تأیید حسابداری - بررسی پرداخت و فاکتور
    /// </summary>
    Accounting = 1,

    /// <summary>
    /// بررسی مدارک - احراز هویت، مدارک حقوقی
    /// </summary>
    DocumentReview = 2,

    /// <summary>
    /// تأیید مدیر فنی - بررسی فنی و تخصیص منابع
    /// </summary>
    TechnicalManager = 4,

    /// <summary>
    /// تحویل به مشتری - آماده‌سازی و ارسال اطلاعات
    /// </summary>
    Delivery = 8,

    /// <summary>
    /// تأیید ناظر - تأیید نهایی
    /// </summary>
    Supervisor = 16
}
