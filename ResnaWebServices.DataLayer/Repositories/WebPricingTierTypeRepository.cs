using Microsoft.EntityFrameworkCore;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Repositories;

/// <summary>
/// ریپازیتوری انواع پله تخفیف
/// </summary>
public class WebPricingTierTypeRepository : GenericRepository<WebPricingTierType>, IWebPricingTierTypeRepository
{
    public WebPricingTierTypeRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت نوع پله با کلید
    /// </summary>
    public async Task<WebPricingTierType?> GetByKeyAsync(string key)
    {
        return await _context.Set<WebPricingTierType>()
            .FirstOrDefaultAsync(t => t.Key == key && !t.IsDeleted);
    }

    /// <summary>
    /// دریافت انواع فعال
    /// </summary>
    public async Task<IEnumerable<WebPricingTierType>> GetActiveAsync()
    {
        return await _context.Set<WebPricingTierType>()
            .Where(t => t.IsActive && !t.IsDeleted)
            .ToListAsync();
    }
}
