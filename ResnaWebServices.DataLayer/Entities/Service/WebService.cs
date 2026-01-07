using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// حالت فعال‌سازی سرویس
/// </summary>
public enum ProvisioningMode
{
    /// <summary>
    /// خودکار - بعد از پرداخت خودکار Provision می‌شود
    /// </summary>
    Auto = 1,

    /// <summary>
    /// دستی - نیاز به تأیید ادمین دارد
    /// </summary>
    Manual = 2
}

/// <summary>
/// سرویس مشتری (هاست، VPS، دامنه و ...)
/// </summary>
public class WebService : BaseEntity
{
    /// <summary>
    /// شماره سرویس (یکتا)
    /// </summary>
    public required string ServiceNumber { get; set; }

    #region ارتباطات اصلی

    /// <summary>
    /// شناسه آیتم سفارش (از کدام سفارش ایجاد شده)
    /// </summary>
    public int OrderItemId { get; set; }

    /// <summary>
    /// شناسه کاربر (مالک سرویس)
    /// </summary>
    public int UserId { get; set; }

    /// <summary>
    /// شناسه آیتم محصول
    /// </summary>
    public int ProductItemId { get; set; }

    /// <summary>
    /// شناسه وضعیت
    /// </summary>
    public int StatusId { get; set; }

    #endregion

    #region CloudProvider

    /// <summary>
    /// شناسه CloudProvider (روی کدام سرور است)
    /// </summary>
    public int? CloudProviderId { get; set; }

    /// <summary>
    /// شناسه نود (برای Proxmox)
    /// </summary>
    public int? CloudProviderNodeId { get; set; }

    /// <summary>
    /// شناسه سرویس در پنل خارجی
    /// </summary>
    public string? ExternalServiceId { get; set; }

    /// <summary>
    /// یوزرنیم در پنل خارجی
    /// </summary>
    public string? ExternalUsername { get; set; }

    #endregion

    #region تنظیمات Provisioning

    /// <summary>
    /// حالت فعال‌سازی
    /// </summary>
    public ProvisioningMode ProvisioningMode { get; set; } = ProvisioningMode.Auto;

    /// <summary>
    /// تعداد تلاش‌های Provision
    /// </summary>
    public int ProvisionAttempts { get; set; }

    /// <summary>
    /// آخرین پیام خطای Provision
    /// </summary>
    public string? LastProvisionError { get; set; }

    #endregion

    #region اطلاعات سرویس

    /// <summary>
    /// دامنه اصلی (برای هاست)
    /// </summary>
    public string? Domain { get; set; }

    /// <summary>
    /// آدرس IP (برای VPS)
    /// </summary>
    public string? IpAddress { get; set; }

    /// <summary>
    /// نام سرویس (ذخیره شده از محصول)
    /// </summary>
    public string? ServiceName { get; set; }

    /// <summary>
    /// توضیحات
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// اطلاعات اضافی سرویس (JSON)
    /// </summary>
    public string? ServiceData { get; set; }

    #endregion

    #region تاریخ‌ها

    /// <summary>
    /// تاریخ شروع سرویس
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// تاریخ انقضا
    /// </summary>
    public DateTime? ExpiryDate { get; set; }

    /// <summary>
    /// تاریخ Provision موفق
    /// </summary>
    public DateTime? ProvisionedDate { get; set; }

    /// <summary>
    /// تاریخ تعلیق
    /// </summary>
    public DateTime? SuspendedDate { get; set; }

    /// <summary>
    /// تاریخ حذف
    /// </summary>
    public DateTime? TerminatedDate { get; set; }

    /// <summary>
    /// آخرین همگام‌سازی با پنل خارجی
    /// </summary>
    public DateTime? LastSyncDate { get; set; }

    /// <summary>
    /// تاریخ بعدی تمدید
    /// </summary>
    public DateTime? NextRenewalDate { get; set; }

    #endregion

    #region Billing

    /// <summary>
    /// مدت زمان (ماه) - برای سازگاری با سیستم قبلی
    /// </summary>
    public int DurationMonths { get; set; } = 1;

    /// <summary>
    /// مدت زمان سرویس به روز
    /// </summary>
    public int DurationDays { get; set; } = 30;

    /// <summary>
    /// مبلغ پرداخت شده
    /// </summary>
    public decimal PaidAmount { get; set; }

    /// <summary>
    /// واحد پول
    /// </summary>
    public string Currency { get; set; } = "تومان";

    #endregion

    #region یادداشت‌ها

    /// <summary>
    /// یادداشت مشتری
    /// </summary>
    public string? CustomerNotes { get; set; }

    /// <summary>
    /// یادداشت ادمین
    /// </summary>
    public string? AdminNotes { get; set; }

    #endregion

    #region روابط

    /// <summary>
    /// آیتم سفارش
    /// </summary>
    public virtual WebOrderItem OrderItem { get; set; } = null!;

    /// <summary>
    /// کاربر (مالک)
    /// </summary>
    public virtual User User { get; set; } = null!;

    /// <summary>
    /// آیتم محصول
    /// </summary>
    public virtual WebProductItem ProductItem { get; set; } = null!;

    /// <summary>
    /// وضعیت
    /// </summary>
    public virtual WebServiceStatus Status { get; set; } = null!;

    /// <summary>
    /// CloudProvider
    /// </summary>
    public virtual WebCloudProvider? CloudProvider { get; set; }

    /// <summary>
    /// نود CloudProvider
    /// </summary>
    public virtual WebCloudProviderNode? CloudProviderNode { get; set; }

    /// <summary>
    /// اطلاعات دسترسی
    /// </summary>
    public virtual ICollection<WebServiceCredential> Credentials { get; set; } = new List<WebServiceCredential>();

    /// <summary>
    /// لاگ‌های سرویس
    /// </summary>
    public virtual ICollection<WebServiceLog> Logs { get; set; } = new List<WebServiceLog>();

    /// <summary>
    /// Job های Provisioning
    /// </summary>
    public virtual ICollection<WebProvisioningJob> ProvisioningJobs { get; set; } = new List<WebProvisioningJob>();

    #endregion
}
