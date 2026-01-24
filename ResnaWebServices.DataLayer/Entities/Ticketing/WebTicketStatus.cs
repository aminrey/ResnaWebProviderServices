using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities.Ticketing;

/// <summary>
/// وضعیت‌های تیکت
/// </summary>
public class WebTicketStatus : BaseEntity
{
    /// <summary>
    /// کلید یکتا (مثل: Open, Closed)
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
    /// کلاس رنگ (Bootstrap)
    /// </summary>
    public string? ColorClass { get; set; }

    /// <summary>
    /// ترتیب نمایش
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// آیا وضعیت نهایی است؟ (تیکت بسته شده)
    /// </summary>
    public bool IsFinal { get; set; } = false;

    /// <summary>
    /// آیا فعال است؟
    /// </summary>
    public bool IsActive { get; set; } = true;

    #region روابط

    /// <summary>
    /// تیکت‌های این وضعیت
    /// </summary>
    public virtual ICollection<WebTicket> Tickets { get; set; } = new List<WebTicket>();

    #endregion
}

/// <summary>
/// کلیدهای وضعیت تیکت
/// </summary>
public static class TicketStatusKeys
{
    /// <summary>
    /// باز - تیکت جدید ایجاد شده
    /// </summary>
    public const string Open = "Open";

    /// <summary>
    /// در حال بررسی - توسط پشتیبانی در دست بررسی است
    /// </summary>
    public const string InProgress = "InProgress";

    /// <summary>
    /// منتظر پاسخ مشتری
    /// </summary>
    public const string WaitingForCustomer = "WaitingForCustomer";

    /// <summary>
    /// منتظر بررسی داخلی - نیاز به هماهنگی داخلی
    /// </summary>
    public const string WaitingForInternal = "WaitingForInternal";

    /// <summary>
    /// حل شده - مشکل برطرف شده اما هنوز بسته نشده
    /// </summary>
    public const string Resolved = "Resolved";

    /// <summary>
    /// بسته شده
    /// </summary>
    public const string Closed = "Closed";

    /// <summary>
    /// بازگشایی شده - تیکت بسته مجدداً باز شده
    /// </summary>
    public const string Reopened = "Reopened";
}
