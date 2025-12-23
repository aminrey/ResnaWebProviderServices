using ResnaWebServices.CommonLayer.Entities;

namespace ResnaWebServices.DataLayer.Entities;

/// <summary>
/// نوع تخفیف (درصدی یا مبلغی)
/// </summary>
public class WebDiscountType : BaseEntity
{
    /// <summary>
    /// نام فارسی
    /// </summary>
    public required string Name { get; set; }

    /// <summary>
    /// نام انگلیسی
    /// </summary>
    public required string NameEn { get; set; }

    /// <summary>
    /// کلید یکتا برای استفاده در کد
    /// </summary>
    public required string Key { get; set; }

    /// <summary>
    /// توضیحات
    /// </summary>
    public string? Description { get; set; }

    /// <summary>
    /// آیا فعال است؟
    /// </summary>
    public bool IsActive { get; set; } = true;

    /// <summary>
    /// تخفیف‌های پلکانی با این نوع
    /// </summary>
    public virtual ICollection<WebPricingTier> PricingTiers { get; set; } = new List<WebPricingTier>();

    /// <summary>
    /// تخفیف‌های عمومی با این نوع
    /// </summary>
    public virtual ICollection<WebDiscount> Discounts { get; set; } = new List<WebDiscount>();
}
