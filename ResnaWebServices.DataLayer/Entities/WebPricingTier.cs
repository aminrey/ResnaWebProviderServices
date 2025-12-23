using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// تخفیف پلکانی (بر اساس مدت زمان یا تعداد)
/// </summary>
public class WebPricingTier : BaseEntity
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
    /// شناسه محصول پایه (null = برای همه محصولات یا دسته)
    /// </summary>
    public int? WebProductId { get; set; }

    /// <summary>
    /// شناسه دسته‌بندی (null = برای همه یا محصول خاص)
    /// </summary>
    public int? CategoryId { get; set; }

    /// <summary>
    /// شناسه نوع پله (مدت زمان یا تعداد)
    /// </summary>
    public int TierTypeId { get; set; }

    /// <summary>
    /// شناسه نوع تخفیف (درصدی یا مبلغی)
    /// </summary>
    public int DiscountTypeId { get; set; }

    /// <summary>
    /// حداقل مقدار (مثلاً ۳ ماه)
    /// </summary>
    public int MinValue { get; set; }

    /// <summary>
    /// حداکثر مقدار (null = بدون محدودیت)
    /// </summary>
    public int? MaxValue { get; set; }

    /// <summary>
    /// مقدار تخفیف (درصد یا مبلغ)
    /// </summary>
    public decimal DiscountValue { get; set; }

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
    /// محصول پایه
    /// </summary>
    public virtual WebProduct? WebProduct { get; set; }

    /// <summary>
    /// دسته‌بندی
    /// </summary>
    public virtual WebProductCategory? Category { get; set; }

    /// <summary>
    /// نوع پله
    /// </summary>
    public virtual WebPricingTierType TierType { get; set; } = null!;

    /// <summary>
    /// نوع تخفیف
    /// </summary>
    public virtual WebDiscountType DiscountType { get; set; } = null!;
}
