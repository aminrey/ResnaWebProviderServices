using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities.Ticketing;

/// <summary>
/// اولویت‌های تیکت
/// شامل تنظیمات SLA برای هر اولویت
/// </summary>
public class WebTicketPriority : BaseEntity
{
    /// <summary>
    /// کلید یکتا (مثل: Low, Normal, High, Critical)
    /// </summary>
    public string Key { get; set; } = null!;

    /// <summary>
    /// نام نمایشی فارسی
    /// </summary>
    public string DisplayName { get; set; } = null!;

    /// <summary>
    /// نام نمایشی انگلیسی
    /// </summary>
    public string? DisplayNameEn { get; set; }

    /// <summary>
    /// توضیحات
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// کلاس آیکون (FontAwesome)
    /// </summary>
    public string? IconClass { get; set; }

    /// <summary>
    /// کلاس رنگ (Bootstrap: danger, warning, info, secondary)
    /// </summary>
    public string? ColorClass { get; set; }

    /// <summary>
    /// ترتیب نمایش (عدد کوچکتر = اولویت بالاتر)
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// مقدار عددی اولویت برای مرتب‌سازی
    /// </summary>
    public int SortValue { get; set; }

    /// <summary>
    /// آیا فعال است؟
    /// </summary>
    public bool IsActive { get; set; } = true;

    #region تنظیمات SLA

    /// <summary>
    /// مهلت اولین پاسخ (ساعت)
    /// TODO: پیاده‌سازی سیستم SLA در آینده
    /// </summary>
    public int? FirstResponseDueHours { get; set; }

    /// <summary>
    /// مهلت حل مشکل (ساعت)
    /// TODO: پیاده‌سازی سیستم SLA در آینده
    /// </summary>
    public int? ResolutionDueHours { get; set; }

    #endregion

    #region روابط

    /// <summary>
    /// تیکت‌های این اولویت
    /// </summary>
    public virtual ICollection<WebTicket> Tickets { get; set; } = new List<WebTicket>();

    #endregion
}

/// <summary>
/// کلیدهای اولویت تیکت
/// </summary>
public static class TicketPriorityKeys
{
    /// <summary>
    /// پایین
    /// </summary>
    public const string Low = "Low";

    /// <summary>
    /// عادی
    /// </summary>
    public const string Normal = "Normal";

    /// <summary>
    /// بالا
    /// </summary>
    public const string High = "High";

    /// <summary>
    /// بحرانی
    /// </summary>
    public const string Critical = "Critical";
}
