using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// موجودیت وضعیت سفارش
/// </summary>
public class WebOrderStatus : BaseEntity
{
    /// <summary>
    /// نام وضعیت
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// نام نمایشی فارسی
    /// </summary>
    public required string DisplayName { get; set; }

    /// <summary>
    /// کلید یکتا برای استفاده در کد
    /// </summary>
    public required string Key { get; set; }

    /// <summary>
    /// توضیحات
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// رنگ نمایشی (برای UI)
    /// </summary>
    public string? ColorClass { get; set; }

    /// <summary>
    /// آیکون (برای UI)
    /// </summary>
    public string? IconClass { get; set; }

    /// <summary>
    /// ترتیب نمایش
    /// </summary>
    public int DisplayOrder { get; set; }

    /// <summary>
    /// آیا فعال است
    /// </summary>
    public bool IsActive { get; set; } = true;

    #region روابط

    /// <summary>
    /// سفارشات با این وضعیت
    /// </summary>
    public virtual ICollection<WebOrder> Orders { get; set; } = new List<WebOrder>();

    #endregion
}

/// <summary>
/// کلیدهای وضعیت سفارش
/// </summary>
public static class OrderStatusKeys
{
    /// <summary>
    /// در انتظار پرداخت
    /// </summary>
    public const string Pending = "Pending";

    /// <summary>
    /// پرداخت شده (در انتظار تأیید ادمین)
    /// </summary>
    public const string Paid = "Paid";

    /// <summary>
    /// تأیید شده توسط ادمین
    /// </summary>
    public const string Confirmed = "Confirmed";

    /// <summary>
    /// فعال
    /// </summary>
    public const string Active = "Active";

    /// <summary>
    /// منقضی شده
    /// </summary>
    public const string Expired = "Expired";

    /// <summary>
    /// لغو شده
    /// </summary>
    public const string Cancelled = "Cancelled";

    /// <summary>
    /// تعلیق شده (غیرفعال)
    /// </summary>
    public const string Suspended = "Suspended";

    /// <summary>
    /// مرجوع شده
    /// </summary>
    public const string Refunded = "Refunded";
}
