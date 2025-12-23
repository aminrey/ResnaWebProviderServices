using ResnaWebServices.DataLayer.Entities;

namespace ResnaWebServices.DataLayer.Interfaces;

/// <summary>
/// اینترفیس ریپازیتوری تخفیف‌های پلکانی
/// </summary>
public interface IWebPricingTierRepository : IGenericRepository<WebPricingTier>
{
    /// <summary>
    /// دریافت همه تخفیف‌های پلکانی با جزئیات
    /// </summary>
    Task<IEnumerable<WebPricingTier>> GetAllWithDetailsAsync();

    /// <summary>
    /// دریافت تخفیف‌های پلکانی یک محصول
    /// </summary>
    Task<IEnumerable<WebPricingTier>> GetByProductIdAsync(int productId);

    /// <summary>
    /// دریافت تخفیف‌های پلکانی یک دسته‌بندی
    /// </summary>
    Task<IEnumerable<WebPricingTier>> GetByCategoryIdAsync(int categoryId);

    /// <summary>
    /// دریافت تخفیف‌های فعال
    /// </summary>
    Task<IEnumerable<WebPricingTier>> GetActiveAsync();

    /// <summary>
    /// دریافت بهترین تخفیف پلکانی برای یک محصول بر اساس مقدار
    /// </summary>
    Task<WebPricingTier?> GetBestTierAsync(int? productId, int? categoryId, int tierTypeId, int value);

    /// <summary>
    /// دریافت تخفیف پلکانی با جزئیات
    /// </summary>
    Task<WebPricingTier?> GetWithDetailsAsync(int id);
}
