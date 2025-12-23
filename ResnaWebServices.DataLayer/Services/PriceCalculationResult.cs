namespace ResnaWebServices.DataLayer.Services;

/// <summary>
/// نتیجه محاسبه قیمت
/// </summary>
public class PriceCalculationResult
{
    /// <summary>
    /// قیمت پایه
    /// </summary>
    public decimal BasePrice { get; set; }

    /// <summary>
    /// درصد تخفیف پلکانی
    /// </summary>
    public decimal? TierDiscountPercent { get; set; }

    /// <summary>
    /// مبلغ تخفیف پلکانی
    /// </summary>
    public decimal? TierDiscountAmount { get; set; }

    /// <summary>
    /// قیمت نهایی
    /// </summary>
    public decimal FinalPrice { get; set; }

    /// <summary>
    /// شناسه تخفیف پلکانی اعمال شده
    /// </summary>
    public int? AppliedPricingTierId { get; set; }

    /// <summary>
    /// نام تخفیف پلکانی اعمال شده
    /// </summary>
    public string? AppliedPricingTierName { get; set; }

    /// <summary>
    /// آیا تخفیفی اعمال شده؟
    /// </summary>
    public bool HasDiscount => TierDiscountAmount.HasValue && TierDiscountAmount > 0;

    #region ویژگی‌های محاسباتی برای گزارش

    /// <summary>
    /// قیمت اصلی (بدون تخفیف)
    /// </summary>
    public decimal OriginalPrice => BasePrice;

    /// <summary>
    /// درصد تخفیف
    /// </summary>
    public decimal DiscountPercent => TierDiscountPercent ?? 0;

    /// <summary>
    /// مبلغ تخفیف
    /// </summary>
    public decimal DiscountAmount => TierDiscountAmount ?? 0;

    /// <summary>
    /// لیست تخفیف‌های اعمال شده
    /// </summary>
    public List<string> AppliedDiscounts
    {
        get
        {
            var discounts = new List<string>();
            if (!string.IsNullOrEmpty(AppliedPricingTierName))
            {
                discounts.Add(AppliedPricingTierName);
            }
            return discounts;
        }
    }

    #endregion
}
