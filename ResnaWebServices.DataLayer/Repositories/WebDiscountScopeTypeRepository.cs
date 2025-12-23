using Microsoft.EntityFrameworkCore;
using ResnaWebServices.DataLayer.Context;
using ResnaWebServices.DataLayer.Entities;
using ResnaWebServices.DataLayer.Interfaces;

namespace ResnaWebServices.DataLayer.Repositories;

/// <summary>
/// ریپازیتوری انواع محدوده تخفیف
/// </summary>
public class WebDiscountScopeTypeRepository : GenericRepository<WebDiscountScopeType>, IWebDiscountScopeTypeRepository
{
    public WebDiscountScopeTypeRepository(ApplicationDbContext context) : base(context)
    {
    }

    /// <summary>
    /// دریافت نوع محدوده با کلید
    /// </summary>
    public async Task<WebDiscountScopeType?> GetByKeyAsync(string key)
    {
        return await _context.Set<WebDiscountScopeType>()
            .FirstOrDefaultAsync(t => t.Key == key && !t.IsDeleted);
    }

    /// <summary>
    /// دریافت انواع فعال
    /// </summary>
    public async Task<IEnumerable<WebDiscountScopeType>> GetActiveAsync()
    {
        return await _context.Set<WebDiscountScopeType>()
            .Where(t => t.IsActive && !t.IsDeleted)
            .ToListAsync();
    }
}
