using Microsoft.EntityFrameworkCore;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Repositories;

/// <summary>
/// ریپازیتوری محدوده تخفیف
/// </summary>
public class WebDiscountScopeRepository : GenericRepository<WebDiscountScope>, IWebDiscountScopeRepository
{
    public WebDiscountScopeRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت محدوده‌های یک تخفیف
    /// </summary>
    public async Task<IEnumerable<WebDiscountScope>> GetByDiscountIdAsync(int discountId)
    {
        return await _context.Set<WebDiscountScope>()
            .Where(s => s.DiscountId == discountId && !s.IsDeleted)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت محدوده‌ها با جزئیات
    /// </summary>
    public async Task<IEnumerable<WebDiscountScope>> GetWithDetailsAsync(int discountId)
    {
        return await _context.Set<WebDiscountScope>()
            .Include(s => s.ScopeType)
            .Where(s => s.DiscountId == discountId && !s.IsDeleted)
            .ToListAsync();
    }

    /// <summary>
    /// حذف همه محدوده‌های یک تخفیف
    /// </summary>
    public async Task DeleteByDiscountIdAsync(int discountId)
    {
        var scopes = await _context.Set<WebDiscountScope>()
            .Where(s => s.DiscountId == discountId && !s.IsDeleted)
            .ToListAsync();

        foreach (var scope in scopes)
        {
            scope.IsDeleted = true;
            scope.DeletedDate = DateTime.Now;
        }
    }
}
