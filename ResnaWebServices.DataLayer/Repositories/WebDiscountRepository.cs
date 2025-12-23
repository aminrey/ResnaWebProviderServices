using Microsoft.EntityFrameworkCore;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Repositories;

/// <summary>
/// ریپازیتوری تخفیف‌های عمومی
/// </summary>
public class WebDiscountRepository : GenericRepository<WebDiscount>, IWebDiscountRepository
{
    public WebDiscountRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت همه تخفیف‌ها با جزئیات
    /// </summary>
    public async Task<IEnumerable<WebDiscount>> GetAllWithDetailsAsync()
    {
        return await _context.Set<WebDiscount>()
            .Include(d => d.DiscountType)
            .Include(d => d.Scopes)
                .ThenInclude(s => s.ScopeType)
            .Where(d => !d.IsDeleted)
            .OrderBy(d => d.Priority)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت تخفیف با کد
    /// </summary>
    public async Task<WebDiscount?> GetByCodeAsync(string code)
    {
        return await _context.Set<WebDiscount>()
            .Include(d => d.DiscountType)
            .Include(d => d.Scopes)
                .ThenInclude(s => s.ScopeType)
            .FirstOrDefaultAsync(d => d.Code == code && !d.IsDeleted);
    }

    /// <summary>
    /// دریافت تخفیف‌های فعال
    /// </summary>
    public async Task<IEnumerable<WebDiscount>> GetActiveAsync()
    {
        return await _context.Set<WebDiscount>()
            .Include(d => d.DiscountType)
            .Where(d => d.IsActive && !d.IsDeleted)
            .OrderBy(d => d.Priority)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت تخفیف‌های معتبر (در بازه زمانی)
    /// </summary>
    public async Task<IEnumerable<WebDiscount>> GetValidDiscountsAsync()
    {
        var now = DateTime.Now;
        return await _context.Set<WebDiscount>()
            .Include(d => d.DiscountType)
            .Include(d => d.Scopes)
                .ThenInclude(s => s.ScopeType)
            .Where(d => d.IsActive && !d.IsDeleted
                && (d.StartDate == null || d.StartDate <= now)
                && (d.EndDate == null || d.EndDate >= now)
                && (d.MaxUsageCount == null || d.UsageCount < d.MaxUsageCount))
            .OrderBy(d => d.Priority)
            .ToListAsync();
    }

    /// <summary>
    /// دریافت تخفیف با محدوده‌ها
    /// </summary>
    public async Task<WebDiscount?> GetWithScopesAsync(int id)
    {
        return await _context.Set<WebDiscount>()
            .Include(d => d.DiscountType)
            .Include(d => d.Scopes)
                .ThenInclude(s => s.ScopeType)
            .FirstOrDefaultAsync(d => d.Id == id && !d.IsDeleted);
    }

    /// <summary>
    /// بررسی یکتا بودن کد تخفیف
    /// </summary>
    public async Task<bool> IsCodeUniqueAsync(string code, int? excludeId = null)
    {
        if (string.IsNullOrWhiteSpace(code))
            return true;

        var query = _context.Set<WebDiscount>()
            .Where(d => d.Code == code && !d.IsDeleted);

        if (excludeId.HasValue)
        {
            query = query.Where(d => d.Id != excludeId.Value);
        }

        return !await query.AnyAsync();
    }

    /// <summary>
    /// افزایش تعداد استفاده
    /// </summary>
    public async Task IncrementUsageCountAsync(int id)
    {
        var discount = await GetByIdAsync(id);
        if (discount != null)
        {
            discount.UsageCount++;
            discount.ModifiedDate = DateTime.Now;
            Update(discount);
        }
    }

    /// <summary>
    /// بررسی اعتبار تخفیف
    /// </summary>
    public async Task<bool> IsValidAsync(int id)
    {
        var now = DateTime.Now;
        return await _context.Set<WebDiscount>()
            .AnyAsync(d => d.Id == id 
                && d.IsActive 
                && !d.IsDeleted
                && (d.StartDate == null || d.StartDate <= now)
                && (d.EndDate == null || d.EndDate >= now)
                && (d.MaxUsageCount == null || d.UsageCount < d.MaxUsageCount));
    }
}
