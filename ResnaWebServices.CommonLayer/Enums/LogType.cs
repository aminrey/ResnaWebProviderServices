namespace ResnaWebServices.CommonLayer.Enums;

/// <summary>
/// انواع عملیات لاگ
/// </summary>
public enum LogType
{
    /// <summary>
    /// ورود به سیستم
    /// </summary>
    Login = 1,

    /// <summary>
    /// خروج از سیستم
    /// </summary>
    Logout = 2,

    /// <summary>
    /// ایجاد رکورد جدید
    /// </summary>
    Create = 3,

    /// <summary>
    /// ویرایش رکورد
    /// </summary>
    Update = 4,

    /// <summary>
    /// حذف رکورد
    /// </summary>
    Delete = 5,

    /// <summary>
    /// مشاهده صفحه
    /// </summary>
    View = 6,

    /// <summary>
    /// خطا
    /// </summary>
    Error = 7,

    /// <summary>
    /// تلاش ناموفق لاگین
    /// </summary>
    SecurityFailed = 8,

    /// <summary>
    /// تخصیص نقش
    /// </summary>
    AssignRole = 9,

    /// <summary>
    /// تغییر رمز عبور
    /// </summary>
    ChangePassword = 10,

    /// <summary>
    /// افزودن به سبد خرید
    /// </summary>
    AddToCart = 11,

    /// <summary>
    /// حذف از سبد خرید
    /// </summary>
    RemoveFromCart = 12,

    /// <summary>
    /// ایجاد سفارش
    /// </summary>
    CreateOrder = 13,

    /// <summary>
    /// لغو سفارش
    /// </summary>
    CancelOrder = 14,

    /// <summary>
    /// درخواست پرداخت
    /// </summary>
    PaymentRequest = 15,

    /// <summary>
    /// پرداخت موفق
    /// </summary>
    PaymentSuccess = 16,

    /// <summary>
    /// پرداخت ناموفق
    /// </summary>
    PaymentFailed = 17,

    /// <summary>
    /// تأیید سفارش توسط ادمین
    /// </summary>
    ConfirmOrder = 18
}
