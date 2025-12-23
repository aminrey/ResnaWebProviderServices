using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Services;

/// <summary>
/// اینترفیس سرویس محاسبه قیمت
/// </summary>
public interface IPricingService
{
    /// <summary>
    /// محاسبه قیمت با تخفیف پلکانی
    /// </summary>
    Task<PriceCalculationResult> CalculatePriceAsync(
        decimal basePrice,
        int? productId,
        int? categoryId,
        int tierTypeId,
        int value);

    /// <summary>
    /// محاسبه قیمت برای آیتم محصول
    /// </summary>
    Task<PriceCalculationResult> CalculateProductItemPriceAsync(
        decimal basePrice,
        int productId,
        int durationMonths);

    /// <summary>
    /// دریافت تخفیف‌های قابل اعمال
    /// </summary>
    Task<IEnumerable<WebPricingTier>> GetApplicableTiersAsync(
        int? productId,
        int? categoryId,
        int tierTypeId,
        int value);
}

/// <summary>
/// سرویس محاسبه قیمت
/// </summary>
public class PricingService : IPricingService
{
    private readonly IUnitOfWork _unitOfWork;
    private const string PercentageKey = "Percentage";
    private const string DurationKey = "Duration";

    public PricingService(IUnitOfWork unitOfWork)
    {
        _unitOfWork = unitOfWork;
    }

    /// <summary>
    /// محاسبه قیمت با تخفیف پلکانی
    /// </summary>
    public async Task<PriceCalculationResult> CalculatePriceAsync(
        decimal basePrice,
        int? productId,
        int? categoryId,
        int tierTypeId,
        int value)
    {
        var result = new PriceCalculationResult
        {
            BasePrice = basePrice,
            FinalPrice = basePrice
        };

        // دریافت بهترین تخفیف پلکانی
        var tier = await _unitOfWork.PricingTiers.GetBestTierAsync(productId, categoryId, tierTypeId, value);

        if (tier == null)
        {
            return result;
        }

        // دریافت نوع تخفیف
        var discountType = await _unitOfWork.DiscountTypes.GetByIdAsync(tier.DiscountTypeId);
        
        if (discountType == null)
        {
            return result;
        }

        // محاسبه تخفیف
        if (discountType.Key == PercentageKey)
        {
            // تخفیف درصدی
            result.TierDiscountPercent = tier.DiscountValue;
            result.TierDiscountAmount = Math.Round(basePrice * tier.DiscountValue / 100, 0);
        }
        else
        {
            // تخفیف مبلغی
            result.TierDiscountAmount = tier.DiscountValue;
            result.TierDiscountPercent = basePrice > 0 
                ? Math.Round(tier.DiscountValue / basePrice * 100, 2) 
                : 0;
        }

        result.FinalPrice = basePrice - (result.TierDiscountAmount ?? 0);
        result.AppliedPricingTierId = tier.Id;
        result.AppliedPricingTierName = tier.Name;

        // اطمینان از اینکه قیمت نهایی منفی نشود
        if (result.FinalPrice < 0)
        {
            result.FinalPrice = 0;
        }

        return result;
    }

    /// <summary>
    /// محاسبه قیمت برای آیتم محصول
    /// </summary>
    public async Task<PriceCalculationResult> CalculateProductItemPriceAsync(
        decimal basePrice,
        int productId,
        int durationMonths)
    {
        // دریافت محصول برای گرفتن دسته‌بندی
        var product = await _unitOfWork.Products.GetByIdAsync(productId);
        int? categoryId = product?.CategoryId;

        // دریافت نوع پله "مدت زمان"
        var durationType = await _unitOfWork.PricingTierTypes.GetByKeyAsync(DurationKey);
        
        if (durationType == null)
        {
            return new PriceCalculationResult
            {
                BasePrice = basePrice,
                FinalPrice = basePrice
            };
        }

        return await CalculatePriceAsync(basePrice, productId, categoryId, durationType.Id, durationMonths);
    }

    /// <summary>
    /// دریافت تخفیف‌های قابل اعمال
    /// </summary>
    public async Task<IEnumerable<WebPricingTier>> GetApplicableTiersAsync(
        int? productId,
        int? categoryId,
        int tierTypeId,
        int value)
    {
        var allTiers = await _unitOfWork.PricingTiers.GetActiveAsync();

        return allTiers
            .Where(t => t.TierTypeId == tierTypeId
                && t.MinValue <= value
                && (t.MaxValue == null || t.MaxValue >= value)
                && (t.WebProductId == null || t.WebProductId == productId)
                && (t.CategoryId == null || t.CategoryId == categoryId))
            .OrderByDescending(t => t.Priority)
            .ThenByDescending(t => t.DiscountValue);
    }
}
