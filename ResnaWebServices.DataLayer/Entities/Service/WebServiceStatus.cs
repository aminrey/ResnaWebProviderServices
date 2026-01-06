using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// وضعیت‌های سرویس
/// </summary>
public class WebServiceStatus : BaseEntity
{
    /// <summary>
    /// کلید یکتا
    /// </summary>
    public required string Key { get; set; }

    /// <summary>
    /// نام نمایشی
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// نام انگلیسی
    /// </summary>
    public string? NameEn { get; set; }

    /// <summary>
    /// توضیحات
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// رنگ نمایشی (CSS class)
    /// </summary>
    public string? ColorClass { get; set; }

    /// <summary>
    /// آیکون (FontAwesome class)
    /// </summary>
    public string? IconClass { get; set; }

    /// <summary>
    /// ترتیب نمایش
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// آیا فعال است؟
    /// </summary>
    public bool IsActive { get; set; } = true;

    #region روابط

    /// <summary>
    /// سرویس‌های با این وضعیت
    /// </summary>
    public virtual ICollection<WebService> Services { get; set; } = new List<WebService>();

    #endregion
}

/// <summary>
/// کلیدهای وضعیت سرویس
/// </summary>
public static class ServiceStatusKeys
{
    /// <summary>
    /// در صف انتظار
    /// </summary>
    public const string Queued = "Queued";

    /// <summary>
    /// منتظر انتخاب سرور توسط ادمین
    /// </summary>
    public const string PendingProvider = "PendingProvider";

    /// <summary>
    /// در حال ساخت
    /// </summary>
    public const string Provisioning = "Provisioning";

    /// <summary>
    /// فعال
    /// </summary>
    public const string Active = "Active";

    /// <summary>
    /// تعلیق شده
    /// </summary>
    public const string Suspended = "Suspended";

    /// <summary>
    /// منقضی شده
    /// </summary>
    public const string Expired = "Expired";

    /// <summary>
    /// حذف شده
    /// </summary>
    public const string Terminated = "Terminated";

    /// <summary>
    /// خطا در ساخت
    /// </summary>
    public const string Failed = "Failed";

    /// <summary>
    /// لغو شده
    /// </summary>
    public const string Cancelled = "Cancelled";

    /// <summary>
    /// بدون ظرفیت
    /// </summary>
    public const string NoCapacity = "NoCapacity";
}
