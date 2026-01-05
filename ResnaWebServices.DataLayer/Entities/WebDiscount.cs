using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// تخفیف عمومی (کد تخفیف، فصلی، اولین خرید و ...)
/// </summary>
public class WebDiscount : BaseEntity
{
    /// <summary>
    /// نام تخفیف
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// نام انگلیسی
    /// </summary>
    public required string NameEn { get; set; }

    /// <summary>
    /// کد تخفیف (null = بدون کد)
    /// </summary>
    public string? Code { get; set; }

    /// <summary>
    /// شناسه نوع تخفیف (درصدی یا مبلغی)
    /// </summary>
    public int DiscountTypeId { get; set; }

    /// <summary>
    /// مقدار تخفیف (درصد یا مبلغ)
    /// </summary>
    public decimal DiscountValue { get; set; }

    /// <summary>
    /// حداقل مبلغ خرید برای اعمال تخفیف
    /// </summary>
    public decimal? MinPurchaseAmount { get; set; }

    /// <summary>
    /// حداکثر مبلغ تخفیف (برای تخفیف درصدی)
    /// </summary>
    public decimal? MaxDiscountAmount { get; set; }

    /// <summary>
    /// تاریخ شروع اعتبار
    /// </summary>
    public DateTime? StartDate { get; set; }

    /// <summary>
    /// تاریخ پایان اعتبار
    /// </summary>
    public DateTime? EndDate { get; set; }

    /// <summary>
    /// حداکثر تعداد استفاده (null = نامحدود)
    /// </summary>
    public int? MaxUsageCount { get; set; }

    /// <summary>
    /// تعداد استفاده شده
    /// </summary>
    public int UsageCount { get; set; }

    /// <summary>
    /// حداکثر استفاده توسط هر کاربر
    /// </summary>
    public int? MaxUsagePerUser { get; set; }

    /// <summary>
    /// آیا فقط برای اولین خرید است؟
    /// </summary>
    public bool IsFirstPurchaseOnly { get; set; }

    /// <summary>
    /// اولویت (برای انتخاب بهترین تخفیف)
    /// </summary>
    public int Priority { get; set; }

    /// <summary>
    /// توضیحات
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// آیا فعال است؟
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// نوع تخفیف
    /// </summary>
    public virtual WebDiscountType DiscountType { get; set; } = null!;

    /// <summary>
    /// محدوده‌های اعمال این تخفیف
    /// </summary>
    public virtual ICollection<WebDiscountScope> Scopes { get; set; } = new List<WebDiscountScope>();

    /// <summary>
    /// آیا تخفیف تیره با کد تخفیف مجاز است؟
    /// </summary>
    public bool AllowTierDiscountWithCode { get; set; } = true;
}
