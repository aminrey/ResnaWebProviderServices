using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// موجودیت وضعیت پرداخت
/// </summary>
public class WebPaymentStatus : BaseEntity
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
    /// پرداخت‌ها با این وضعیت
    /// </summary>
    public virtual ICollection<WebPayment> Payments { get; set; } = new List<WebPayment>();

    #endregion
}

/// <summary>
/// کلیدهای وضعیت پرداخت
/// </summary>
public static class PaymentStatusKeys
{
    /// <summary>
    /// در انتظار پرداخت
    /// </summary>
    public const string Pending = "Pending";

    /// <summary>
    /// موفق
    /// </summary>
    public const string Success = "Success";

    /// <summary>
    /// ناموفق
    /// </summary>
    public const string Failed = "Failed";

    /// <summary>
    /// لغو شده توسط کاربر
    /// </summary>
    public const string Cancelled = "Cancelled";

    /// <summary>
    /// مرجوع شده
    /// </summary>
    public const string Refunded = "Refunded";
}
