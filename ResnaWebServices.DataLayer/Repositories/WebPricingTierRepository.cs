using Microsoft.EntityFrameworkCore;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Repositories;

/// <summary>
/// ریپازیتوری تخفیف‌های پلکانی
/// </summary>
public class WebPricingTierRepository : GenericRepository<WebPricingTier>, IWebPricingTierRepository
{
    public WebPricingTierRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت همه تخفیف‌های پلکانی با جزئیات
    /// </summary>
    public async Task<IEnumerable<WebPricingTier>> GetAllWithDetailsAsync()
    {
        return await _context.Set<WebPricingTier>()
            .Include(t => t.WebProduct)
            .Include(t => t.Category)
            .Include(t => t.TierType)
            .Include(t => t.DiscountType)
            .Where(t => !t.IsDeleted)
            .OrderBy(t => t.Priority)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت تخفیف‌های پلکانی یک محصول
    /// </summary>
    public async Task<IEnumerable<WebPricingTier>> GetByProductIdAsync(int productId)
    {
        return await _context.Set<WebPricingTier>()
            .Include(t => t.TierType)
            .Include(t => t.DiscountType)
            .Where(t => t.WebProductId == productId && !t.IsDeleted)
            .OrderBy(t => t.MinValue)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت تخفیف‌های پلکانی یک دسته‌بندی
    /// </summary>
    public async Task<IEnumerable<WebPricingTier>> GetByCategoryIdAsync(int categoryId)
    {
        return await _context.Set<WebPricingTier>()
            .Include(t => t.TierType)
            .Include(t => t.DiscountType)
            .Where(t => t.CategoryId == categoryId && !t.IsDeleted)
            .OrderBy(t => t.MinValue)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت تخفیف‌های فعال
    /// </summary>
    public async Task<IEnumerable<WebPricingTier>> GetActiveAsync()
    {
        return await _context.Set<WebPricingTier>()
            .Include(t => t.WebProduct)
            .Include(t => t.Category)
            .Include(t => t.TierType)
            .Include(t => t.DiscountType)
            .Where(t => t.IsActive && !t.IsDeleted)
            .OrderBy(t => t.Priority)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت بهترین تخفیف پلکانی برای یک محصول بر اساس مقدار
    /// </summary>
    public async Task<WebPricingTier?> GetBestTierAsync(int? productId, int? categoryId, int tierTypeId, int value)
    {
        var query = _context.Set<WebPricingTier>()
            .Include(t => t.DiscountType)
            .Where(t => t.IsActive && !t.IsDeleted && t.TierTypeId == tierTypeId);

        // فیلتر بر اساس محصول یا دسته‌بندی
        if (productId.HasValue)
        {
            query = query.Where(t => t.WebProductId == productId || t.WebProductId == null);
        }
        
        if (categoryId.HasValue)
        {
            query = query.Where(t => t.CategoryId == categoryId || t.CategoryId == null);
        }

        // فیلتر بر اساس بازه مقدار
        query = query.Where(t => t.MinValue <= value && (t.MaxValue == null || t.MaxValue >= value));

        // انتخاب بهترین تخفیف (با بالاترین اولویت و بیشترین مقدار تخفیف)
        return await query
            .OrderByDescending(t => t.Priority)
            .ThenByDescending(t => t.DiscountValue)
            .FirstOrDefaultAsync();
    }

    /// <summary>
    /// دریافت تخفیف پلکانی با جزئیات
    /// </summary>
    public async Task<WebPricingTier?> GetWithDetailsAsync(int id)
    {
        return await _context.Set<WebPricingTier>()
            .Include(t => t.WebProduct)
            .Include(t => t.Category)
            .Include(t => t.TierType)
            .Include(t => t.DiscountType)
            .FirstOrDefaultAsync(t => t.Id == id && !t.IsDeleted);
    }
}
