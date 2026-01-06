using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// نوع عملیات روی سرویس
/// </summary>
public enum ServiceLogAction
{
    /// <summary>
    /// ایجاد سرویس
    /// </summary>
    Created = 1,

    /// <summary>
    /// انتخاب Provider
    /// </summary>
    ProviderSelected = 2,

    /// <summary>
    /// شروع Provisioning
    /// </summary>
    ProvisioningStarted = 3,

    /// <summary>
    /// Provision موفق
    /// </summary>
    Provisioned = 4,

    /// <summary>
    /// خطا در Provision
    /// </summary>
    ProvisionFailed = 5,

    /// <summary>
    /// تلاش مجدد
    /// </summary>
    Retry = 6,

    /// <summary>
    /// فعال‌سازی
    /// </summary>
    Activated = 7,

    /// <summary>
    /// تعلیق
    /// </summary>
    Suspended = 8,

    /// <summary>
    /// رفع تعلیق
    /// </summary>
    Unsuspended = 9,

    /// <summary>
    /// حذف
    /// </summary>
    Terminated = 10,

    /// <summary>
    /// تمدید
    /// </summary>
    Renewed = 11,

    /// <summary>
    /// تغییر پکیج
    /// </summary>
    PackageChanged = 12,

    /// <summary>
    /// همگام‌سازی
    /// </summary>
    Synced = 13,

    /// <summary>
    /// تغییر وضعیت
    /// </summary>
    StatusChanged = 14,

    /// <summary>
    /// به‌روزرسانی اطلاعات
    /// </summary>
    Updated = 15,

    /// <summary>
    /// مشاهده اطلاعات دسترسی
    /// </summary>
    CredentialViewed = 16,

    /// <summary>
    /// تغییر رمز عبور
    /// </summary>
    PasswordChanged = 17,

    /// <summary>
    /// یادداشت اضافه شد
    /// </summary>
    NoteAdded = 18,

    /// <summary>
    /// انقضا
    /// </summary>
    Expired = 19,

    /// <summary>
    /// لغو
    /// </summary>
    Cancelled = 20,

    /// <summary>
    /// سایر
    /// </summary>
    Other = 99
}

/// <summary>
/// لاگ عملیات سرویس
/// </summary>
public class WebServiceLog : BaseEntity
{
    /// <summary>
    /// شناسه سرویس
    /// </summary>
    public int ServiceId { get; set; }

    /// <summary>
    /// نوع عملیات
    /// </summary>
    public ServiceLogAction Action { get; set; }

    /// <summary>
    /// پیام
    /// </summary>
    public required string Message { get; set; }

    /// <summary>
    /// پیام انگلیسی
    /// </summary>
    public string? MessageEn { get; set; }

    /// <summary>
    /// جزئیات (JSON)
    /// </summary>
    public string? Details { get; set; }

    /// <summary>
    /// شناسه کاربر انجام‌دهنده (null = سیستم)
    /// </summary>
    public int? UserId { get; set; }

    /// <summary>
    /// آدرس IP
    /// </summary>
    public string? IpAddress { get; set; }

    /// <summary>
    /// آیا موفق بود؟
    /// </summary>
    public bool IsSuccess { get; set; } = true;

    /// <summary>
    /// پیام خطا
    /// </summary>
    public string? ErrorMessage { get; set; }

    #region روابط

    /// <summary>
    /// سرویس مربوطه
    /// </summary>
    public virtual WebService Service { get; set; } = null!;

    /// <summary>
    /// کاربر انجام‌دهنده
    /// </summary>
    public virtual User? User { get; set; }

    #endregion
}
